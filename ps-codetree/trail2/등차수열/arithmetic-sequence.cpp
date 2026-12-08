#include <iostream>
#include <algorithm>
using namespace std;

int n;
int a[100];

// k의 등차수열을 구하기
int get_count(int k){
    int ret = 0;
    for(int i=0; i<n; ++i){
        for(int j=i+1; j<n; ++j){
            int d1 = a[j] - k;
            int d2 = k - a[i];
            if(d1 == d2) ret++;
        }
    }
    return ret;
}

int main() {
    cin >> n;

    for (int i = 0; i < n; i++) {
        cin >> a[i];
    }

    int ans = 0;

    // 특정 값 사이에 있어야하니까 1과 100이 될 수는 없음
    for(int k=2; k<100; ++k){
        ans = max(ans, get_count(k));
    }

    cout << ans;

    return 0;
}