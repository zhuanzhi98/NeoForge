// -*- coding: utf-8 -*-
// 内置 CE — 方向感知多轮差分（HP↓, 跳跃↑, 重力不变, 速度↑）
#include "features.h"
#include "memory.h"
#include <vector>
#include <cstring>
#include <algorithm>
#include <atomic>
#include <cstdio>

extern std::atomic<bool> 上帝模式, 超级跳跃, 零重力, 三倍速, 解锁外观, 冻结计时, 穿墙模式;

struct FCand { DWORD_PTR addr; float val; float prev; int deltaSign; /* 1=↑ -1=↓ 0=不变 */ };
struct SRegion { DWORD_PTR start; SIZE_T size; };

struct CEScan {
    const char* name; float lo, hi;
    int  direction;  // 筛选方向: 0=任意变化 1=增大 -1=减小
    std::vector<FCand> cand;
    std::vector<SRegion> regions;
    bool regionsDone=false;
    int  scanIdx=0, passCount=0, monIdx=0, monFrame=0, totalCand=0, passCand=0;
    DWORD_PTR addr=0; float value=0;
};

static CEScan scanners[]={
    {"F2生命", 1.0f, 1000.0f, -1}, // HP: 受伤=减小
    {"F3跳跃", 2.0f, 30.0f,   1},  // 跳跃力: 跳起=增大
    {"F4重力", 9.7f, 9.9f,   0},  // 重力: 不变=被持续写入
    {"F5速度", 0.9f, 2.0f,   1},  // 移速: 移动=增大
};

static void discover(CEScan& s){
    if(s.regionsDone)return;
    HANDLE h=内存::获取句柄();if(!h)return;
    DWORD_PTR a=0x10000;
    while(a<0x7FFFFFFFFFFFULL){
        MEMORY_BASIC_INFORMATION m;
        if(!VirtualQueryEx(h,(LPCVOID)a,&m,sizeof(m)))break;
        if(m.State==MEM_COMMIT&&(m.Protect&(PAGE_READWRITE|PAGE_EXECUTE_READWRITE))&&m.RegionSize>=4096)
            s.regions.push_back({(DWORD_PTR)m.BaseAddress,std::min(m.RegionSize,(SIZE_T)256*1024)});
        if(s.regions.size()>=10000)break;
        a=(DWORD_PTR)m.BaseAddress+m.RegionSize;
    }
    s.regionsDone=true;
}

// 第1轮扫描
static void pass1(CEScan& s){
    if(s.passCount>0)return;
    discover(s);if(s.regions.empty())return;
    int end=std::min(s.scanIdx+200,(int)s.regions.size());
    for(int i=s.scanIdx;i<end;i++){
        std::vector<BYTE> b(s.regions[i].size);
        if(!内存::读(s.regions[i].start,b.data(),s.regions[i].size))continue;
        for(SIZE_T o=0;o+4<=s.regions[i].size&&(int)s.cand.size()<100000;o+=4){
            float v;memcpy(&v,b.data()+o,4);
            if(v>=s.lo&&v<=s.hi&&v==v)s.cand.push_back({s.regions[i].start+o,v,v,0});
        }
    }
    s.scanIdx=end;
    if(s.scanIdx>=(int)s.regions.size()||(int)s.cand.size()>=100000){
        s.totalCand=(int)s.cand.size();s.monIdx=0;s.monFrame=0;
    }
}

// 监测+方向筛选
static void monitor(CEScan& s){
    if(s.scanIdx<(int)s.regions.size()||s.addr||s.cand.empty())return;
    HANDLE h=内存::获取句柄();if(!h)return;
    s.monFrame++;

    int end=std::min(s.monIdx+500,(int)s.cand.size());
    for(int i=s.monIdx;i<end;i++){
        float cur;
        if(内存::读(s.cand[i].addr,&cur,sizeof(cur))&&cur>=s.lo&&cur<=s.hi){
            float diff=cur-s.cand[i].prev;
            int sign=(diff>0.05f)?1:((diff<-0.05f)?-1:0);
            if(sign!=0)s.cand[i].deltaSign=sign;
            s.cand[i].prev=cur;
        }
    }
    s.monIdx=end;

    // 完整监测一轮后筛选
    if(s.monIdx>=(int)s.cand.size()&&s.monFrame>120){
        s.monIdx=0;s.passCount++;

        std::vector<FCand> filtered;
        if(s.direction==0){ // 任意变化
            for(auto& c:s.cand)if(c.deltaSign!=0){c.deltaSign=0;filtered.push_back(c);}
        }else{ // 特定方向
            for(auto& c:s.cand)if(c.deltaSign==s.direction){c.deltaSign=0;filtered.push_back(c);}
        }
        // 如果按方向筛掉太多(<5)，回退到任意变化
        if((int)filtered.size()<5&&s.direction!=0){
            filtered.clear();
            for(auto& c:s.cand)if(c.deltaSign!=0){c.deltaSign=0;filtered.push_back(c);}
        }

        s.passCand=(int)filtered.size();
        s.cand=std::move(filtered);
        s.monFrame=0;

        if((int)s.cand.size()<=50&&!s.cand.empty()){
            std::sort(s.cand.begin(),s.cand.end(),[](auto&a,auto&b){return abs(a.deltaSign)>abs(b.deltaSign);});
            s.addr=s.cand[0].addr;s.value=s.cand[0].prev;
        }
        if(s.passCount>=5&&!s.cand.empty()&&!s.addr){
            s.addr=s.cand[0].addr;s.value=s.cand[0].prev;
        }
    }
}

static void updateAll(){
    for(auto& s:scanners){discover(s);pass1(s);monitor(s);}
}

// 应用功能
static void f2(){if(scanners[0].addr&&上帝模式.load())内存::写值<float>(scanners[0].addr,scanners[0].value);}
static void f3(){if(!超级跳跃.load())return;CEScan&s=scanners[1];if(s.addr){float v;内存::读(s.addr,&v,sizeof(v));内存::写值<float>(s.addr,v*5.0f);}}
static void f4(){if(!零重力.load())return;if(scanners[2].addr)内存::写值<float>(scanners[2].addr,0.0f);}
static void f5(){if(!三倍速.load())return;CEScan&s=scanners[3];if(s.addr){float v;内存::读(s.addr,&v,sizeof(v));内存::写值<float>(s.addr,v*3.0f);}}
static void f6(){}
static void f7(){}
static DWORD_PTR colAddr=0;
static void f8(){
    if(!穿墙模式.load()){colAddr=0;return;}
    if(!colAddr&&scanners[0].addr){
        HANDLE h=内存::获取句柄();if(!h)return;
        for(DWORD_PTR a=scanners[0].addr-0x40000;a<scanners[0].addr+0x40000;a+=4){
            MEMORY_BASIC_INFORMATION m;
            if(!VirtualQueryEx(h,(LPCVOID)a,&m,sizeof(m))){a=(DWORD_PTR)m.BaseAddress+m.RegionSize-4;continue;}
            if(m.State!=MEM_COMMIT)continue;
            uint32_t v;if(内存::读((DWORD_PTR)m.BaseAddress,&v,sizeof(v))&&(v==1||v==3||v==7||v==15)){colAddr=(DWORD_PTR)m.BaseAddress;break;}
            a=(DWORD_PTR)m.BaseAddress+m.RegionSize-4;
        }
    }
    if(colAddr)内存::写值<uint32_t>(colAddr,0);
}

// 物品生成
#include "globals.h"
static DWORD_PTR inv[5]={0};static int invN=0;static bool invDone=false;
namespace 功能 {
bool 自动生成物品(int id,int cnt){
    if(id<=0||cnt<=0||!scanners[0].addr)return false;
    HANDLE h=内存::获取句柄();if(!h)return false;
    DWORD_PTR anchor=scanners[0].addr;
    if(!invDone){
        for(DWORD_PTR a=anchor-0x100000;a<anchor+0x100000&&invN<5;a+=8){
            MEMORY_BASIC_INFORMATION m;
            if(!VirtualQueryEx(h,(LPCVOID)a,&m,sizeof(m))){a=(DWORD_PTR)m.BaseAddress+m.RegionSize-8;continue;}
            if(m.State!=MEM_COMMIT||!(m.Protect&(PAGE_READWRITE|PAGE_EXECUTE_READWRITE))){a=(DWORD_PTR)m.BaseAddress+m.RegionSize-8;continue;}
            DWORD_PTR p[5];if(!内存::读(a,p,sizeof(p)))continue;
            int v=0;for(int i=0;i<5;i++)if(p[i]>=0x200000000ULL&&p[i]<0x400000000ULL)v++;
            if(v>=3){for(int i=0;i<5;i++)inv[i]=p[i];invN=5;invDone=true;break;}
            a=(DWORD_PTR)m.BaseAddress+m.RegionSize-8;
        }
        invDone=true;
    }
    int w=0;
    for(int i=0;i<invN&&w<cnt;i++)
        if(inv[i]>=0x200000000ULL)
            for(int o=0x10;o<=0x30;o+=4)
                if(内存::写值<int>(inv[i]+o,id)){w++;break;}
    return w>0;
}
}

// 主循环
static bool opened=false;
namespace 功能 {
void 应用(){
    if(!opened){opened=内存::打开进程();if(!opened)return;}
    updateAll();f2();f3();f4();f5();f6();f7();f8();
}
DWORD_PTR 获取玩家地址(){return scanners[0].addr;}
int 获取扫描进度(){auto&s=scanners[0];if(s.addr)return 100;if(s.regions.empty())return 0;if(s.scanIdx<(int)s.regions.size())return(s.scanIdx*50)/(int)s.regions.size();return 50+std::min(s.passCount*10,50);}
int 获取候选数(){return scanners[0].totalCand;}
int 获取已扫帧(){return scanners[0].monFrame;}
bool 玩家是否已定位(){return scanners[0].addr!=0;}
int 获取扫描阶段(){auto&s=scanners[0];if(s.addr)return 4;return s.scanIdx>=(int)s.regions.size()?s.passCount+2:1;}
int 获取阶段2候选(){return scanners[0].passCand;}
bool 进程已附加(){return opened;}
int 区域数量(){return (int)scanners[0].regions.size();}
static bool rdy(int i){return i<4&&scanners[i].addr!=0;}
static int cnt(int i){return i<4?scanners[i].totalCand:0;}
int 超级跳跃候选数(){return cnt(1);}bool 超级跳跃就绪(){return rdy(1);}
int 零重力候选数(){return cnt(2);}bool 零重力就绪(){return rdy(2);}
int 三倍速候选数(){return cnt(3);}bool 三倍速就绪(){return rdy(3);}
int 穿墙候选数(){return colAddr?1:0;}bool 穿墙就绪(){return colAddr!=0;}
int 背包槽位数(){return invN;}
int 筛选轮次(int i){return i<4?scanners[i].passCount:0;}
int 当前候选(int i){return i<4?(int)scanners[i].cand.size():0;}
}
