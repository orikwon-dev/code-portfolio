#include <iostream>
#include <algorithm>
using namespace std;

int n;
int arr[100];

int calc_score(int removed_idx){
    int ret = 0;
    for(int i=0; i<n; ++i){
        int left = i;
        int right = i+1;

        if(left == removed_idx) continue;
        if(right == removed_idx) right += 1;
        if(left == n-1 || right == n) break;

        int d = abs(arr[left] - arr[right]);
        ret += d;
    }

    return ret;
}

int main() {
    cin >> n;

    for (int i = 0; i < n; i++) {
        cin >> arr[i];
    }

    int ans = 987654321;

    // 2배로 만들 원소
    for(int i=0; i<n; i++){
        arr[i] *= 2;
        // 제거할 원소(2배로 만든 것과 같아도 됨)
        for(int j=0; j<n; j++){
            ans = min(ans, calc_score(j));
        }
        arr[i] /= 2;
    }

    cout << ans;

    return 0;
}