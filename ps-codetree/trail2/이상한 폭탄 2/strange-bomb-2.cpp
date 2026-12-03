#include <iostream>
#include <algorithm>

using namespace std;

int N, K;
int num[100];

bool explosion(int a, int b);
int main() {
    cin >> N >> K;

    for (int i = 0; i < N; i++) {
        cin >> num[i];
    }

    int ans = -1;

    // 번호가 같고, 거리가 K 이하이면 터진다
    for(int i=0; i<N; i++){
        for(int j=i+1; j<N; j++){
            if(!explosion(i,j)) continue;
            ans = max(ans, num[i]);
        }
    }

    cout << ans;

    return 0;
}

bool explosion(int a, int b){
    if(num[a] != num[b]) return false;
    return (b-a) <= K;
}