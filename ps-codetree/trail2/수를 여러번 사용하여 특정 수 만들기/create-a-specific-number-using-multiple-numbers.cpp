#include <iostream>

using namespace std;

int A, B, C;

int main() {
    cin >> A >> B >> C;

    // A와 B를 0번 이상 더해서 만들 수 있는 C이하의 수 중 가장 큰 값
    int ans = 0;
    for(int i=0; i<=1000; i++)
        for(int j=0; j<=1000; j++){
            int sum = A * i + B * j;
            if(sum <= C && sum > ans) ans = sum;
        }

    cout << ans;
    return 0;
}