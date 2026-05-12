#pragma once
#include "globals.h"

namespace Hooks {

// ============= Initialization =============

/// Installs all Vulkan hooks via MinHook. Call from DllMain thread.
bool InstallHooks();

/// Removes all hooks. Call on DLL unload.
void RemoveHooks();

// ============= WndProc Hook =============

/// Our custom WndProc to handle keyboard input for the trainer.
extern WNDPROC g_originalWndProc;
LRESULT CALLBACK WndProcHook(HWND hWnd, UINT uMsg, WPARAM wParam, LPARAM lParam);

// ============= ImGui Vulkan Setup =============

/// Initializes the ImGui Vulkan backend with the captured swapchain state.
bool InitImGuiVulkan();

/// Renders a single ImGui frame onto the Vulkan command buffer.
void RenderImGuiFrame(VkCommandBuffer commandBuffer);

/// Cleans up ImGui Vulkan resources (call on swapchain destruction).
void CleanupImGuiVulkan();

/// Recreates ImGui resources for a resized swapchain.
void RecreateImGuiForSwapchain(VkSwapchainKHR newSwapchain);

/// Installs additional hooks after device creation (swapchain, present).
bool InstallPostDeviceHooks();

} // namespace Hooks
