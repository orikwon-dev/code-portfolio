#include <iostream>
#include <algorithm>
using namespace std;

int n;
int h[100];

int cnt_iceburg(int s){
    bool prev = false;
    int ret = 0;
    for(int i=0; i<n; i++){
        if(h[i] <= s) prev = false;
        if(h[i] > s)
        {
            if(!prev) ret++;
            prev = true;
        }
    }
    return ret;
}

int main() {
    cin >> n;

    for (int i = 0; i < n; i++) {
        cin >> h[i];
    }

    // 가능한 빙산의 최대 갯수 = 연속하지 않은 경우에만 해당
    int ans = 0;
    for(int s = 0; s <= 1000; s++){
        ans = max(ans, cnt_iceburg(s));
    }

    cout << ans;

    return 0;
}