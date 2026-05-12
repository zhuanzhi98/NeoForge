// -*- coding: utf-8 -*-
#pragma execution_character_set("utf-8")
#include "menu.h"
#include "globals.h"
#include <imgui.h>
#include <string>

namespace Menu {

static const char* BoolToStr(bool v) { return v ? "ON" : "OFF"; }
static ImVec4 BoolToColor(bool v) { return v ? ImVec4(0, 1, 0, 1) : ImVec4(1, 0, 0, 1); }

void RenderToggle(const char* label, std::atomic<bool>& var, const char* hotkey) {
    bool v = var.load();
    ImGui::TextColored(BoolToColor(v), "%s", v ? "ON" : "OFF");
    ImGui::SameLine(80);
    if (ImGui::Button((std::string(hotkey) + " " + label).c_str(), ImVec2(250, 0))) {
        var.store(!v);
    }
}

void Render() {
    if (!Trainer::menuVisible.load()) return;

    ImGui::SetNextWindowSize(ImVec2(380, 320), ImGuiCond_FirstUseEver);
    ImGui::Begin("Pratfall Trainer", nullptr, 
        ImGuiWindowFlags_NoResize | ImGuiWindowFlags_NoCollapse);

    ImGui::TextColored(ImVec4(1, 1, 0, 1), "Pratfall 内置修改器");
    ImGui::Separator();

    RenderToggle("上帝模式",    Trainer::bGodMode,           "F2");
    RenderToggle("超级跳跃",    Trainer::bSuperJump,          "F3");
    RenderToggle("零重力",      Trainer::bZeroGravity,       "F4");
    RenderToggle("速度 x3",     Trainer::bSpeedX3,           "F5");
    RenderToggle("解锁外观",    Trainer::bUnlockAppearances,  "F6");
    RenderToggle("冻结计时",    Trainer::bFreezeTimer,       "F7");
    RenderToggle("穿墙模式",    Trainer::bWallhack,          "F8");

    ImGui::Separator();
    ImGui::TextColored(ImVec4(0.5f, 0.5f, 0.5f, 1), "F1: 开关菜单 | 功能通过内存修改实现");

    ImGui::End();
}

} // namespace Menu
