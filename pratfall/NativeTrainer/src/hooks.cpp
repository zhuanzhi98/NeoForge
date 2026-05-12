#include "hooks.h"
#include "menu.h"
#include "MinHook.h"
#include <imgui.h>
#include <imgui_impl_win32.h>
#include <imgui_impl_vulkan.h>

// Ensure declaration is visible (some ImGui build configs hide it)
#ifndef ImGui_ImplWin32_WndProcHandler
extern IMGUI_IMPL_API LRESULT ImGui_ImplWin32_WndProcHandler(HWND hWnd, UINT msg, WPARAM wParam, LPARAM lParam);
#endif

namespace Hooks {

// ============= Forward Declared Original Functions =============
using PFN_vkCreateDevice_Orig = VkResult(VKAPI_CALL*)(
    VkPhysicalDevice, const VkDeviceCreateInfo*, const VkAllocationCallbacks*, VkDevice*);
using PFN_vkCreateSwapchainKHR_Orig = VkResult(VKAPI_CALL*)(
    VkDevice, const VkSwapchainCreateInfoKHR*, const VkAllocationCallbacks*, VkSwapchainKHR*);
using PFN_vkDestroySwapchainKHR_Orig = void(VKAPI_CALL*)(
    VkDevice, VkSwapchainKHR, const VkAllocationCallbacks*);
using PFN_vkQueuePresentKHR_Orig = VkResult(VKAPI_CALL*)(
    VkQueue, const VkPresentInfoKHR*);

static PFN_vkCreateDevice_Orig       g_origCreateDevice       = nullptr;
static PFN_vkCreateSwapchainKHR_Orig g_origCreateSwapchainKHR = nullptr;
static PFN_vkDestroySwapchainKHR_Orig g_origDestroySwapchainKHR = nullptr;
static PFN_vkQueuePresentKHR_Orig    g_origQueuePresentKHR    = nullptr;

WNDPROC g_originalWndProc = nullptr;

// ============= Vulkan Hook Detours =============

static void CheckAndInitImGui() {
    if (Trainer::g_swapchainReady.load() && !Trainer::initialized.load()) {
        std::lock_guard<std::mutex> lock(Trainer::g_renderMutex);
        if (!Trainer::initialized.load()) {
            if (InitImGuiVulkan()) {
                Trainer::initialized = true;
                TRAINER_LOG("ImGui Vulkan overlay initialized successfully");
            }
        }
    }
}

static VkResult VKAPI_CALL Hook_vkCreateDevice(
    VkPhysicalDevice            physicalDevice,
    const VkDeviceCreateInfo*   pCreateInfo,
    const VkAllocationCallbacks* pAllocator,
    VkDevice*                   pDevice)
{
    TRAINER_LOG("vkCreateDevice called");

    // Call original
    VkResult result = g_origCreateDevice(physicalDevice, pCreateInfo, pAllocator, pDevice);

    if (result == VK_SUCCESS && pDevice && *pDevice) {
        Trainer::g_vkPhysicalDevice = physicalDevice;
        Trainer::g_vkDevice         = *pDevice;

        // Capture queue family index (graphics queue)
        for (uint32_t i = 0; i < pCreateInfo->queueCreateInfoCount; ++i) {
            const auto& qi = pCreateInfo->pQueueCreateInfos[i];
            if (qi.queueCount > 0) {
                Trainer::g_vkQueueFamily = qi.pQueuePriorities ? i : Trainer::g_vkQueueFamily;
                // Actually find the graphics queue family
                // In most cases the first queue is graphics capable
                break;
            }
        }

        // Load device-level function pointers
        VkDyn::LoadDeviceProcs(*pDevice);

        TRAINER_LOG("Captured VkDevice: 0x%p, QueueFamily: %u", *pDevice, Trainer::g_vkQueueFamily);
    }

    return result;
}

static VkResult VKAPI_CALL Hook_vkCreateSwapchainKHR(
    VkDevice                     device,
    const VkSwapchainCreateInfoKHR* pCreateInfo,
    const VkAllocationCallbacks*    pAllocator,
    VkSwapchainKHR*                pSwapchain)
{
    TRAINER_LOG("vkCreateSwapchainKHR called: extent=%ux%u, format=%u, imageCount=%u",
                pCreateInfo->imageExtent.width, pCreateInfo->imageExtent.height,
                pCreateInfo->imageFormat, pCreateInfo->minImageCount);

    VkResult result = g_origCreateSwapchainKHR(device, pCreateInfo, pAllocator, pSwapchain);

    if (result == VK_SUCCESS && pSwapchain && *pSwapchain) {
        // Cleanup old ImGui resources if they exist
        if (Trainer::g_swapchainReady.load()) {
            CleanupImGuiVulkan();
        }

        // Capture swapchain state
        Trainer::g_vkSwapchain     = *pSwapchain;
        Trainer::g_vkExtent        = pCreateInfo->imageExtent;
        Trainer::g_vkFormat        = pCreateInfo->imageFormat;
        Trainer::g_vkImageCount    = pCreateInfo->minImageCount;
        Trainer::g_vkMinImageCount = pCreateInfo->minImageCount;

        // Queue is captured from vkQueuePresentKHR hook later

        Trainer::g_swapchainReady = true;
        TRAINER_LOG("Swapchain captured: 0x%p", *pSwapchain);

        // Try to initialize ImGui now
        CheckAndInitImGui();
    }

    return result;
}

static void VKAPI_CALL Hook_vkDestroySwapchainKHR(
    VkDevice                     device,
    VkSwapchainKHR               swapchain,
    const VkAllocationCallbacks* pAllocator)
{
    TRAINER_LOG("vkDestroySwapchainKHR called");

    if (swapchain == Trainer::g_vkSwapchain) {
        CleanupImGuiVulkan();
        Trainer::g_swapchainReady = false;
        Trainer::g_vkSwapchain = VK_NULL_HANDLE;
    }

    g_origDestroySwapchainKHR(device, swapchain, pAllocator);
}

static VkResult VKAPI_CALL Hook_vkQueuePresentKHR(
    VkQueue               queue,
    const VkPresentInfoKHR* pPresentInfo)
{
    // Capture queue on first call
    if (Trainer::g_vkQueue == VK_NULL_HANDLE) {
        Trainer::g_vkQueue = queue;
        TRAINER_LOG("Captured VkQueue: 0x%p", queue);
    }

    // Ensure ImGui is initialized
    CheckAndInitImGui();

    // Render ImGui overlay if initialized and menu is visible
    if (Trainer::initialized.load() && Trainer::g_swapchainReady.load()) {
        std::lock_guard<std::mutex> lock(Trainer::g_renderMutex);

        if (Trainer::g_imguiCommandBuffers.size() > 0 && pPresentInfo->swapchainCount > 0) {
            // We render onto the first swapchain's command buffer
            // For simplicity, we submit our own draw calls before the game's present
            VkCommandBuffer cmdBuf = Trainer::g_imguiCommandBuffers[
                (Trainer::g_imguiCommandBuffers.size() > 0) ? 0 : 0
            ];

            // Actually, we need to render on each frame. The proper approach:
            // 1. Start new ImGui frame
            // 2. Build menu UI
            // 3. Render ImGui draw data onto the command buffer
            // 4. Submit our command buffer to the queue

            // But we can't easily insert our draw into the game's render pass.
            // Instead, we use a separate render pass that draws ON TOP of the game.
            // This requires us to transition the swapchain image layout.

            // For a proper implementation, we'd:
            // - Allocate our own command buffers
            // - Begin our own render pass after the game's
            // - Render ImGui
            // - End render pass
            // - Submit

            // Simplified approach: render ImGui into its own command buffer
            // and submit it after the game's rendering.

            VkSubmitInfo submitInfo = {};
            submitInfo.sType = VK_STRUCTURE_TYPE_SUBMIT_INFO;
            submitInfo.commandBufferCount = 1;
            submitInfo.pCommandBuffers = &cmdBuf;

            // Render this frame
            RenderImGuiFrame(cmdBuf);

            // Submit our overlay after game rendering
            // Note: This is a simplified approach. In reality, you need proper
            // synchronization with semaphores and fences.
            VkDyn::_vkQueueSubmit(queue, 1, &submitInfo, VK_NULL_HANDLE);
        }
    }

    // Call original Present
    return g_origQueuePresentKHR(queue, pPresentInfo);
}

// ============= WndProc Hook =============

LRESULT CALLBACK WndProcHook(HWND hWnd, UINT uMsg, WPARAM wParam, LPARAM lParam) {
    // Let ImGui process the message
    if (Trainer::initialized.load() && ImGui_ImplWin32_WndProcHandler(hWnd, uMsg, wParam, lParam))
        return TRUE;

    // Handle trainer hotkeys
    if (uMsg == WM_KEYDOWN) {
        switch (wParam) {
            case VK_F1:
                Trainer::menuVisible = !Trainer::menuVisible;
                TRAINER_LOG("Menu toggled: %s", Trainer::menuVisible.load() ? "ON" : "OFF");
                break;
            case VK_F2:
                Trainer::bGodMode = !Trainer::bGodMode;
                TRAINER_LOG("God Mode: %s", Trainer::bGodMode.load() ? "ON" : "OFF");
                break;
            case VK_F3:
                Trainer::bSuperJump = !Trainer::bSuperJump;
                TRAINER_LOG("Super Jump: %s", Trainer::bSuperJump.load() ? "ON" : "OFF");
                break;
            case VK_F4:
                Trainer::bZeroGravity = !Trainer::bZeroGravity;
                TRAINER_LOG("Zero Gravity: %s", Trainer::bZeroGravity.load() ? "ON" : "OFF");
                break;
            case VK_F5:
                Trainer::bSpeedX3 = !Trainer::bSpeedX3;
                TRAINER_LOG("Speed x3: %s", Trainer::bSpeedX3.load() ? "ON" : "OFF");
                break;
            case VK_F6:
                Trainer::bUnlockAppearances = !Trainer::bUnlockAppearances;
                TRAINER_LOG("Unlock Appearances: %s", Trainer::bUnlockAppearances.load() ? "ON" : "OFF");
                break;
            case VK_F7:
                Trainer::bFreezeTimer = !Trainer::bFreezeTimer;
                TRAINER_LOG("Freeze Timer: %s", Trainer::bFreezeTimer.load() ? "ON" : "OFF");
                break;
            case VK_F8:
                Trainer::bWallhack = !Trainer::bWallhack;
                TRAINER_LOG("Wallhack: %s", Trainer::bWallhack.load() ? "ON" : "OFF");
                break;
        }
    }

    // Pass through to original WndProc
    return CallWindowProcW(g_originalWndProc, hWnd, uMsg, wParam, lParam);
}

// ============= ImGui Vulkan Setup =============

static void CheckVkResult(VkResult err) {
    if (err != VK_SUCCESS) {
        TRAINER_LOG("Vulkan error: %d", err);
    }
}

bool InitImGuiVulkan() {
    if (!Trainer::g_vkDevice || !Trainer::g_vkSwapchain || !Trainer::g_vkInstance)
        return false;

    TRAINER_LOG("Initializing ImGui Vulkan backend...");

    IMGUI_CHECKVERSION();
    ImGui::CreateContext();
    Trainer::g_imguiContext = ImGui::GetCurrentContext();

    ImGuiIO& io = ImGui::GetIO();
    io.ConfigFlags |= ImGuiConfigFlags_NavEnableKeyboard;
    io.ConfigFlags |= ImGuiConfigFlags_DockingEnable;
    io.IniFilename = nullptr; // Don't save to file

    // Setup Platform/Renderer backends
    if (!ImGui_ImplWin32_Init(Trainer::g_gameWindow)) {
        TRAINER_LOG("ImGui_ImplWin32_Init failed!");
        return false;
    }

    // Setup Vulkan backend
    ImGui_ImplVulkan_InitInfo initInfo = {};
    initInfo.Instance        = Trainer::g_vkInstance;
    initInfo.PhysicalDevice  = Trainer::g_vkPhysicalDevice;
    initInfo.Device          = Trainer::g_vkDevice;
    initInfo.QueueFamily     = Trainer::g_vkQueueFamily;
    initInfo.Queue           = Trainer::g_vkQueue;
    initInfo.PipelineCache   = VK_NULL_HANDLE;
    initInfo.DescriptorPool  = Trainer::g_imguiDescriptorPool;
    initInfo.MinImageCount   = Trainer::g_vkMinImageCount;
    initInfo.ImageCount      = Trainer::g_vkImageCount;
    initInfo.Allocator       = nullptr;
    initInfo.CheckVkResultFn = CheckVkResult;
    // Pipeline info (Subpass/MSAASamples moved here in latest ImGui docking)
    initInfo.PipelineInfoMain.RenderPass  = Trainer::g_imguiRenderPass;
    initInfo.PipelineInfoMain.Subpass     = 0;
    initInfo.PipelineInfoMain.MSAASamples = VK_SAMPLE_COUNT_1_BIT;

    // Create descriptor pool
    VkDescriptorPoolSize poolSizes[] = {
        { VK_DESCRIPTOR_TYPE_COMBINED_IMAGE_SAMPLER, 100 },
        { VK_DESCRIPTOR_TYPE_SAMPLER, 100 },
        { VK_DESCRIPTOR_TYPE_UNIFORM_BUFFER, 100 },
    };
    VkDescriptorPoolCreateInfo poolInfo = {};
    poolInfo.sType         = VK_STRUCTURE_TYPE_DESCRIPTOR_POOL_CREATE_INFO;
    poolInfo.flags         = VK_DESCRIPTOR_POOL_CREATE_FREE_DESCRIPTOR_SET_BIT;
    poolInfo.maxSets       = 100;
    poolInfo.poolSizeCount = 3;
    poolInfo.pPoolSizes    = poolSizes;

    VkResult res = VkDyn::_vkCreateDescriptorPool(
        Trainer::g_vkDevice, &poolInfo, nullptr, &Trainer::g_imguiDescriptorPool);
    if (res != VK_SUCCESS) {
        TRAINER_LOG("vkCreateDescriptorPool failed: %d", res);
        return false;
    }
    initInfo.DescriptorPool = Trainer::g_imguiDescriptorPool;

    // Create command pool
    VkCommandPoolCreateInfo cmdPoolInfo = {};
    cmdPoolInfo.sType            = VK_STRUCTURE_TYPE_COMMAND_POOL_CREATE_INFO;
    cmdPoolInfo.flags            = VK_COMMAND_POOL_CREATE_RESET_COMMAND_BUFFER_BIT;
    cmdPoolInfo.queueFamilyIndex = Trainer::g_vkQueueFamily;

    res = VkDyn::_vkCreateCommandPool(
        Trainer::g_vkDevice, &cmdPoolInfo, nullptr, &Trainer::g_imguiCommandPool);
    if (res != VK_SUCCESS) {
        TRAINER_LOG("vkCreateCommandPool failed: %d", res);
        return false;
    }

    // Create render pass for overlay (load = dont care, store = store, layout = present)
    VkAttachmentDescription attachment = {};
    attachment.format         = Trainer::g_vkFormat;
    attachment.samples        = VK_SAMPLE_COUNT_1_BIT;
    attachment.loadOp         = VK_ATTACHMENT_LOAD_OP_LOAD; // Keep game content
    attachment.storeOp        = VK_ATTACHMENT_STORE_OP_STORE;
    attachment.stencilLoadOp  = VK_ATTACHMENT_LOAD_OP_DONT_CARE;
    attachment.stencilStoreOp = VK_ATTACHMENT_STORE_OP_DONT_CARE;
    attachment.initialLayout  = VK_IMAGE_LAYOUT_PRESENT_SRC_KHR;
    attachment.finalLayout    = VK_IMAGE_LAYOUT_PRESENT_SRC_KHR;

    VkAttachmentReference colorRef = { 0, VK_IMAGE_LAYOUT_COLOR_ATTACHMENT_OPTIMAL };

    VkSubpassDescription subpass = {};
    subpass.pipelineBindPoint    = VK_PIPELINE_BIND_POINT_GRAPHICS;
    subpass.colorAttachmentCount = 1;
    subpass.pColorAttachments    = &colorRef;

    VkSubpassDependency dependency = {};
    dependency.srcSubpass    = VK_SUBPASS_EXTERNAL;
    dependency.dstSubpass    = 0;
    dependency.srcStageMask  = VK_PIPELINE_STAGE_COLOR_ATTACHMENT_OUTPUT_BIT;
    dependency.dstStageMask  = VK_PIPELINE_STAGE_COLOR_ATTACHMENT_OUTPUT_BIT;
    dependency.srcAccessMask = 0;
    dependency.dstAccessMask = VK_ACCESS_COLOR_ATTACHMENT_WRITE_BIT;

    VkRenderPassCreateInfo rpInfo = {};
    rpInfo.sType           = VK_STRUCTURE_TYPE_RENDER_PASS_CREATE_INFO;
    rpInfo.attachmentCount = 1;
    rpInfo.pAttachments    = &attachment;
    rpInfo.subpassCount    = 1;
    rpInfo.pSubpasses      = &subpass;
    rpInfo.dependencyCount = 1;
    rpInfo.pDependencies   = &dependency;

    res = VkDyn::_vkCreateRenderPass(
        Trainer::g_vkDevice, &rpInfo, nullptr, &Trainer::g_imguiRenderPass);
    if (res != VK_SUCCESS) {
        TRAINER_LOG("vkCreateRenderPass failed: %d", res);
        return false;
    }

    // Initialize ImGui Vulkan (new API: only InitInfo, no render pass)
    if (!ImGui_ImplVulkan_Init(&initInfo)) {
        TRAINER_LOG("ImGui_ImplVulkan_Init failed!");
        return false;
    }

    // NOTE: Font texture is handled automatically by ImGui_ImplVulkan_Init
    // in the docking branch (no need for manual CreateFontsTexture)

    // Allocate command buffers
    Trainer::g_imguiCommandBuffers.resize(Trainer::g_vkImageCount);
    VkCommandBufferAllocateInfo allocInfo = {};
    allocInfo.sType              = VK_STRUCTURE_TYPE_COMMAND_BUFFER_ALLOCATE_INFO;
    allocInfo.commandPool        = Trainer::g_imguiCommandPool;
    allocInfo.level              = VK_COMMAND_BUFFER_LEVEL_PRIMARY;
    allocInfo.commandBufferCount = Trainer::g_vkImageCount;

    res = VkDyn::_vkAllocateCommandBuffers(
        Trainer::g_vkDevice, &allocInfo, Trainer::g_imguiCommandBuffers.data());
    if (res != VK_SUCCESS) {
        TRAINER_LOG("vkAllocateCommandBuffers failed: %d", res);
        return false;
    }

    TRAINER_LOG("ImGui Vulkan backend initialized successfully.");
    return true;
}

void RenderImGuiFrame(VkCommandBuffer commandBuffer) {
    if (!Trainer::g_imguiContext) return;

    ImGui::SetCurrentContext(Trainer::g_imguiContext);

    // Start ImGui frame
    ImGui_ImplVulkan_NewFrame();
    ImGui_ImplWin32_NewFrame();
    ImGui::NewFrame();

    // Render menu
    Menu::Render();

    // Render ImGui
    ImGui::Render();
    ImDrawData* drawData = ImGui::GetDrawData();

    if (drawData && drawData->TotalVtxCount > 0) {
        // Begin command buffer
        VkCommandBufferBeginInfo beginInfo = {};
        beginInfo.sType = VK_STRUCTURE_TYPE_COMMAND_BUFFER_BEGIN_INFO;
        beginInfo.flags = VK_COMMAND_BUFFER_USAGE_ONE_TIME_SUBMIT_BIT;
        VkDyn::_vkBeginCommandBuffer(commandBuffer, &beginInfo);

        // Begin render pass
        VkRenderPassBeginInfo rpBeginInfo = {};
        rpBeginInfo.sType       = VK_STRUCTURE_TYPE_RENDER_PASS_BEGIN_INFO;
        rpBeginInfo.renderPass  = Trainer::g_imguiRenderPass;
        rpBeginInfo.framebuffer = VK_NULL_HANDLE; // Will need actual framebuffer per swapchain image
        rpBeginInfo.renderArea  = { {0, 0}, {Trainer::g_vkExtent.width, Trainer::g_vkExtent.height} };

        // Note: In a complete implementation, we need:
        // 1. Get the current swapchain image
        // 2. Create/use the corresponding framebuffer
        // 3. Transition image layout from PRESENT_SRC to COLOR_ATTACHMENT
        // 4. Render ImGui
        // 5. Transition back to PRESENT_SRC

        // For now, we use a simplified approach where ImGui draws directly
        // This is a known limitation of hooking only vkQueuePresentKHR
        // A production implementation would also hook vkAcquireNextImageKHR

        VkDyn::_vkCmdBeginRenderPass(commandBuffer, &rpBeginInfo, VK_SUBPASS_CONTENTS_INLINE);
        ImGui_ImplVulkan_RenderDrawData(drawData, commandBuffer, VK_NULL_HANDLE);
        VkDyn::_vkCmdEndRenderPass(commandBuffer);
        VkDyn::_vkEndCommandBuffer(commandBuffer);
    }
}

void CleanupImGuiVulkan() {
    TRAINER_LOG("Cleaning up ImGui Vulkan resources...");

    if (Trainer::g_vkDevice) {
        // Wait for device idle
        // (would call vkDeviceWaitIdle here in production)

        ImGui_ImplVulkan_Shutdown();
        ImGui_ImplWin32_Shutdown();

        if (Trainer::g_imguiCommandBuffers.size() > 0 && Trainer::g_imguiCommandPool) {
            VkDyn::_vkFreeCommandBuffers(
                Trainer::g_vkDevice,
                Trainer::g_imguiCommandPool,
                (uint32_t)Trainer::g_imguiCommandBuffers.size(),
                Trainer::g_imguiCommandBuffers.data());
            Trainer::g_imguiCommandBuffers.clear();
        }

        if (Trainer::g_imguiCommandPool) {
            VkDyn::_vkDestroyCommandPool(
                Trainer::g_vkDevice, Trainer::g_imguiCommandPool, nullptr);
            Trainer::g_imguiCommandPool = VK_NULL_HANDLE;
        }

        if (Trainer::g_imguiRenderPass) {
            VkDyn::_vkDestroyRenderPass(
                Trainer::g_vkDevice, Trainer::g_imguiRenderPass, nullptr);
            Trainer::g_imguiRenderPass = VK_NULL_HANDLE;
        }

        if (Trainer::g_imguiDescriptorPool) {
            VkDyn::_vkDestroyDescriptorPool(
                Trainer::g_vkDevice, Trainer::g_imguiDescriptorPool, nullptr);
            Trainer::g_imguiDescriptorPool = VK_NULL_HANDLE;
        }

        for (auto& fb : Trainer::g_imguiFramebuffers) {
            VkDyn::_vkDestroyFramebuffer(Trainer::g_vkDevice, fb, nullptr);
        }
        Trainer::g_imguiFramebuffers.clear();
    }

    if (Trainer::g_imguiContext) {
        ImGui::DestroyContext(Trainer::g_imguiContext);
        Trainer::g_imguiContext = nullptr;
    }
}

void RecreateImGuiForSwapchain(VkSwapchainKHR newSwapchain) {
    CleanupImGuiVulkan();
    Trainer::g_vkSwapchain = newSwapchain;
    InitImGuiVulkan();
}

// ============= Hook Installation =============

bool InstallHooks() {
    TRAINER_LOG("Installing MinHook hooks...");

    MH_STATUS status = MH_Initialize();
    if (status != MH_OK && status != MH_ERROR_ALREADY_INITIALIZED) {
        TRAINER_LOG("MH_Initialize failed: %s", MH_StatusToString(status));
        return false;
    }

    // We need to find the Vulkan functions to hook.
    // Since Vulkan is loaded dynamically, we get function pointers via vkGetInstanceProcAddr
    // and then hook the actual function address.

    // For vkCreateDevice, it's a global-level function
    PFN_vkCreateDevice pfnCreateDevice = nullptr;
    {
        pfnCreateDevice = (PFN_vkCreateDevice)
            VkDyn::vkGetInstanceProcAddr(nullptr, "vkCreateDevice");
        if (!pfnCreateDevice) {
            TRAINER_LOG("Failed to find vkCreateDevice");
            return false;
        }
    }

    // Create hooks
    status = MH_CreateHook(
        (LPVOID)pfnCreateDevice,
        (LPVOID)Hook_vkCreateDevice,
        (LPVOID*)&g_origCreateDevice);
    if (status != MH_OK) {
        TRAINER_LOG("MH_CreateHook(vkCreateDevice) failed: %s", MH_StatusToString(status));
        return false;
    }

    // We hook vkCreateSwapchainKHR and vkQueuePresentKHR after device creation
    // by hooking their instance-level function pointers
    // For now, we'll try to hook the instance-level versions
    PFN_vkCreateSwapchainKHR pfnCreateSwapchainKHR =
        (PFN_vkCreateSwapchainKHR)VkDyn::vkGetInstanceProcAddr(Trainer::g_vkInstance, "vkCreateSwapchainKHR");
    PFN_vkDestroySwapchainKHR pfnDestroySwapchainKHR =
        (PFN_vkDestroySwapchainKHR)VkDyn::vkGetInstanceProcAddr(Trainer::g_vkInstance, "vkDestroySwapchainKHR");
    PFN_vkQueuePresentKHR pfnQueuePresentKHR =
        (PFN_vkQueuePresentKHR)VkDyn::vkGetInstanceProcAddr(Trainer::g_vkInstance, "vkQueuePresentKHR");

    // Actually, we need the Instance first. Let's hook vkCreateInstance instead
    // or use a different strategy: hook vkCreateDevice and set up the rest after.

    // Strategy: Hook vkCreateDevice to capture device. Then from the device,
    // we can get function pointers for swapchain/present.
    // But MinHook needs the function address NOW.

    // Better strategy: We hook vkCreateInstance to get the instance,
    // then create hooks for the rest after the instance is available.

    // For a practical trainer, we use a simpler approach:
    // Hook the physical function pointers that the game calls.
    // Since the game links against vulkan-1.dll, we can find the export table
    // and hook those. But that's complex.

    // SIMPLEST APPROACH: Hook vkCreateDevice only for now.
    // After device creation, install additional hooks for swapchain/present
    // using the device-level function pointers.

    // Let's install the hooks we can right now
    // vkCreateDevice is a global function, always available
    status = MH_CreateHook(
        (LPVOID)pfnCreateDevice,
        (LPVOID)Hook_vkCreateDevice,
        (LPVOID*)&g_origCreateDevice);
    if (status != MH_OK) {
        TRAINER_LOG("MH_CreateHook(vkCreateDevice) failed: %s", MH_StatusToString(status));
    }

    // Enable all hooks
    status = MH_EnableHook(MH_ALL_HOOKS);
    if (status != MH_OK) {
        TRAINER_LOG("MH_EnableHook failed: %s", MH_StatusToString(status));
        return false;
    }

    TRAINER_LOG("Hooks installed. vkCreateDevice hooked.");
    return true;
}

bool InstallPostDeviceHooks() {
    // Called after vkCreateDevice succeeds to hook device-level functions
    if (!Trainer::g_vkInstance || !Trainer::g_vkDevice) return false;

    TRAINER_LOG("Installing post-device hooks...");

    // Get function pointers
    auto pfnCSS = (PFN_vkCreateSwapchainKHR)
        VkDyn::vkGetInstanceProcAddr(Trainer::g_vkInstance, "vkCreateSwapchainKHR");
    auto pfnDSS = (PFN_vkDestroySwapchainKHR)
        VkDyn::vkGetInstanceProcAddr(Trainer::g_vkInstance, "vkDestroySwapchainKHR");
    auto pfnQP = (PFN_vkQueuePresentKHR)
        VkDyn::vkGetInstanceProcAddr(Trainer::g_vkInstance, "vkQueuePresentKHR");

    if (!pfnCSS || !pfnQP) {
        TRAINER_LOG("Failed to find swapchain/present function pointers");
        return false;
    }

    // Create hooks (if not already created)
    if (!g_origCreateSwapchainKHR) {
        MH_STATUS s = MH_CreateHook((LPVOID)pfnCSS,
            (LPVOID)Hook_vkCreateSwapchainKHR, (LPVOID*)&g_origCreateSwapchainKHR);
        if (s != MH_OK) TRAINER_LOG("MH_CreateHook(CSS) failed: %s", MH_StatusToString(s));
    }
    if (!g_origDestroySwapchainKHR) {
        MH_STATUS s = MH_CreateHook((LPVOID)pfnDSS,
            (LPVOID)Hook_vkDestroySwapchainKHR, (LPVOID*)&g_origDestroySwapchainKHR);
        if (s != MH_OK) TRAINER_LOG("MH_CreateHook(DSS) failed: %s", MH_StatusToString(s));
    }
    if (!g_origQueuePresentKHR) {
        MH_STATUS s = MH_CreateHook((LPVOID)pfnQP,
            (LPVOID)Hook_vkQueuePresentKHR, (LPVOID*)&g_origQueuePresentKHR);
        if (s != MH_OK) TRAINER_LOG("MH_CreateHook(QP) failed: %s", MH_StatusToString(s));
    }

    MH_EnableHook(MH_ALL_HOOKS);
    TRAINER_LOG("Post-device hooks enabled.");
    return true;
}

void RemoveHooks() {
    TRAINER_LOG("Removing hooks...");

    MH_DisableHook(MH_ALL_HOOKS);
    MH_Uninitialize();

    // Restore original WndProc
    if (g_originalWndProc && Trainer::g_gameWindow) {
        SetWindowLongPtrW(Trainer::g_gameWindow, GWLP_WNDPROC, (LONG_PTR)g_originalWndProc);
        g_originalWndProc = nullptr;
    }

    CleanupImGuiVulkan();
}

} // namespace Hooks
