#include <iostream>
#include <algorithm>
using namespace std;

int X, Y;

int digit_sum(int n){
    int ret = 0;
    while(n > 0){
        ret += (n % 10);
        n /= 10;
    }

    return ret;
}

int main() {
    cin >> X >> Y;

    int ans = 0;
    for(int i=X; i<=Y; ++i){
        ans = max(ans, digit_sum(i));
    }
    cout << ans;

    return 0;
}