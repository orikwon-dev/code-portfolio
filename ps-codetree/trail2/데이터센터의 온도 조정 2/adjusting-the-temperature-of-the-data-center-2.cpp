#include <iostream>
#include <algorithm>

using namespace std;

int N, C, G, H;
int Ta[1000], Tb[1000];

int total_work(int t){
    int ret = 0;
    for(int i=0; i<N; i++){
        if(t < Ta[i]) ret += C;
        else if(t <= Tb[i]) ret += G;
        else ret += H;
    }
    return ret;
}

int main() {
    cin >> N >> C >> G >> H;

    for (int i = 0; i < N; i++) {
        cin >> Ta[i] >> Tb[i];
    }

    int ans = 0;
    for(int t = -1; t<=1001; t++){
        ans = max(ans, total_work(t));
    }
    cout << ans;

    return 0;
}