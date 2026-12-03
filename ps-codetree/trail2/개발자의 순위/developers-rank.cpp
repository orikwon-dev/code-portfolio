#include <iostream>

using namespace std;

int k, n;
int arr[10][20];
int dev_rank[10][21]; // 두번째 인덱스 = 개발자의 번호(1부터 시작)

int main() {
    cin >> k >> n;

    for (int i = 0; i < k; i++)
    {
        for (int j = 0; j < n; j++) 
        {
            cin >> arr[i][j];

            // 각 경기별 N번 개발자의 순위를 씀
            dev_rank[i][arr[i][j]] = j+i;
        }
    }

    int ans = 0;

    // a 번 개발자가 b번 개발자보다 순위가 높았던 서로 다른 순서쌍 구하기
    for(int a=1; a<=n; a++){
        for(int b=1; b<=n; b++){
            if(a==b) continue;
            bool all_win = true;
            for(int i=0; i<k; i++){
                int rank_a = dev_rank[i][a];
                int rank_b = dev_rank[i][b];
                if(rank_a > rank_b){
                    all_win = false;
                    break;
                }
            }
            if(all_win) ans++;
        }
    }

    cout << ans;

    return 0;
}