#include <iostream>
#include <algorithm>
using namespace std;

int T, a, b;
char c[100];
int x[100];

int get_d(int k, char target){
    int minDist = 1000;
    for(int i=0; i<T; ++i){
        if(c[i] != target) continue;
        minDist = min(minDist, abs(k-x[i]));
    }
    return minDist;
}

int main() {
    cin >> T >> a >> b;

    for (int i = 0; i < T; i++) {
        // i번째 글자의 위치
        cin >> c[i] >> x[i];
    }

    // k에서 가장 가까운 s: d1
    // k에서 가장 가까운 n: d2
    // d1 <= d2 인 위치 k를 특별한 위치라고 함
    // 특별한 위치의 갯수는?
    int ans = 0;
    for(int k=a; k<=b; ++k){
        int d1 = get_d(k, 'S');
        int d2 = get_d(k, 'N');
        if(d1 <= d2) ans++;
    }
    cout << ans;

    return 0;
}