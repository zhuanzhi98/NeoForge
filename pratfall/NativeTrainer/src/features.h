#pragma once
#include <atomic>
#include <windows.h>

namespace 功能 {

void 应用();
DWORD_PTR 获取玩家地址();
int  获取扫描进度();
int  获取候选数();
int  获取已扫帧();
bool 玩家是否已定位();
int  获取扫描阶段();
int  获取阶段2候选();
bool 进程已附加();
int  区域数量();

int  超级跳跃候选数(); bool 超级跳跃就绪();
int  零重力候选数();   bool 零重力就绪();
int  三倍速候选数();   bool 三倍速就绪();
int  穿墙候选数();     bool 穿墙就绪();
int  背包槽位数();

// CE 筛选状态
int  筛选轮次(int featureIdx); // 0=F2,1=F3,2=F4,3=F5
int  当前候选(int featureIdx);

bool 自动生成物品(int numericId, int count);

} // namespace 功能
