#include <iostream>
#include <algorithm>
using namespace std;

int n;
int x[100], y[100];

// 축을 지정했을 때, 사분면 내의 가장 많은 점의 수(M)를 반환
int split_count(int axis_x, int axis_y){
    int area[4] = {0,0,0,0};

    for(int i=0; i<n; ++i){
        int cx = x[i];
        int cy = y[i];

        // 점의 위치는 홀수, 축의 위치는 짝수라서 같은 값이 나올 일은 없다.
        if(cx > axis_x && cy > axis_y){
            area[0]++;
        }else if(cx < axis_x && cy > axis_y){
            area[1]++;
        }else if(cx < axis_x && cy < axis_y){
            area[2]++;
        }else if(cx > axis_x && cy < axis_y){
            area[3]++;
        }
    }

    int M = 0;
    for(int i=0; i<4; ++i){
        M = max(M, area[i]);
    }

    return M;
}

int main() {
    cin >> n;

    for (int i = 0; i < n; i++) {
        cin >> x[i] >> y[i];
    }

    int ans = 9876543210;
    for(int i=0; i<=100; i+=2){
        for(int j=0; j<=100; j+=2){
            ans = min(ans, split_count(i,j));
        }
    }

    cout << ans;
    return 0;
}