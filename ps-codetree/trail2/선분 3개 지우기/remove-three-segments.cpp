#include <iostream>

using namespace std;

int n;
int l[10], r[10];
bool excepted[10] = {0};
bool hasIntersection(int idx);

int main() {
    cin >> n;

    for (int i = 0; i < n; i++) {
        cin >> l[i] >> r[i];
    }

    // 선분 세 개를 고르는 방법의 수
    // N의 최대는 10 이라 4중 반복문을 돌아도 문제 없음
    int ans = 0;
    for(int i=0; i<n; ++i)
        for(int j=i+1; j<n; ++j)
            for(int k=j+1; k<n; ++k){
                excepted[i] = excepted[j] = excepted[k] = true;

                bool match = true;
                for(int p=0; p<n; ++p){
                    if(p == i || p == j || p == k) continue;
                    if(hasIntersection(p)){
                        match = false;
                        break;
                    }
                }

                if(match) ans++;

                excepted[i] = excepted[j] = excepted[k] = false;
            }

    cout << ans;

    return 0;
}

bool hasIntersection(int idx){
    for(int i=0; i<n; ++i){
        if(idx == i) continue;
        if(excepted[i]) continue;
        if(l[i]<=r[idx] && r[idx] <= r[i]) return true;
        if(l[i]<=l[idx] && l[idx] <= r[i]) return true;
    }

    return false;
}