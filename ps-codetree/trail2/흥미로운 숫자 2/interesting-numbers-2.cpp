#include <iostream>

using namespace std;

int X, Y;

bool is_interesting(int n){
    int arr[11]={0};
    while(n > 0){
        arr[n%10]++;
        n /= 10;
    }

    bool cnt_same_number = false;
    bool cnt_one_number = false;
    for(int i=0; i<=10; ++i){
        if(arr[i] == 0) continue;
        if(cnt_same_number && arr[i] > 1) return false;
        if(cnt_one_number && arr[i] == 1) return false;
        if(arr[i] > 1) cnt_same_number = true;

        // 최소 세 자리라서 두 숫자 모두 하나씩만 등장하는 케이스는 상정 안 해도 됨
        if(arr[i] == 1) cnt_one_number = true;
    }

    return cnt_one_number && cnt_same_number;
}

int main() {
    cin >> X >> Y;

    int ans = 0;
    for(int i=X; i<=Y; ++i){
        if(is_interesting(i)) ans++;
    }
    cout << ans;

    return 0;
}