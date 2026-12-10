#include <iostream>

using namespace std;

int X, Y;

bool isPalindrome(int n){
    // 자릿수 저장
    int digits[10] = {0};
    int len = 0;
    while(n > 0){
        digits[len++] = (n%10);
        n /= 10;
    }

    int l = 0;
    int r = len-1;
    while(l < r){
        if(digits[l++] != digits[r--]) return false;
    }

    return true;
}

int main() {
    cin >> X >> Y;

    int ans = 0;
    for(int i=X; i<=Y; ++i){
        if(isPalindrome(i)) ans++;
    }
    cout << ans;

    return 0;
}