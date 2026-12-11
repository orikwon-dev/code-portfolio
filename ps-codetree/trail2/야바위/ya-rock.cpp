#include <iostream>
#include <algorithm>
using namespace std;

int N;
int a[100], b[100], c[100];

int get_score(int start){
    int cur = start;
    int score = 0;
    
    for(int i=0; i<N; ++i){
        // 현재 위치에 해당하면 바꿔치기
        if(a[i] == cur) cur = b[i];
        else if(b[i] == cur) cur = a[i];

        if(cur == c[i]) score++;
    }

    return score;
}

int main() {
    cin >> N;

    for (int i = 0; i < N; i++) {
        cin >> a[i] >> b[i] >> c[i];
    }

    // a번 위치와 b번 위치를 맞바꾼 뒤 c에 있는 종이컵을 열어 조약돌이 있으면 1점
    // 처음에 어느 위치에 넣었을 때 점수가 높을지 계산하기
    // 컵은 1~3번까지 있음
    int max_score = 0;
    for(int i=1; i<=3; ++i){
        max_score = max(max_score, get_score(i));
    }
    cout << max_score;

    return 0;
}