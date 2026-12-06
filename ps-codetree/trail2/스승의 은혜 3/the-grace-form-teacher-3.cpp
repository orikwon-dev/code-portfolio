#include <iostream>
#include <algorithm>
#include <vector>

using namespace std;

int N, B;
int P[1000];
int S[1000];
vector<pair<int,int>> v;

// 물건 값과 배송비의 합을 오름차순 정렬
bool cmp(pair<int,int>& a, pair<int,int>&b){
    int sum_a = a.first+a.second;
    int sum_b = b.first+b.second;
    if(sum_a == sum_b) return a.first < b.first;
    return sum_a < sum_b;
}

int main() {
    cin >> N >> B;

    for (int i = 0; i < N; i++) {
        // 선물 가격과 배송비
        cin >> P[i] >> S[i];
        v.emplace_back(P[i], S[i]);
    }

    sort(v.begin(), v.end(), cmp);

    int ans = 0;

    // 할인 적용
    for(int i=0; i<N; ++i){
        // 합계 및 학생수 카운트
        int total = 0;
        int cnt = 0;
        v[i].first = v[i].first/2;
        for(int j=0; j<N; ++j){
            int sum =v[j].first + v[j].second;
            if(total + sum > B) continue; 
            total += v[j].first + v[j].second;
            if(total > B) break;
            cnt++;
        }
        v[i].first = v[i].first*2;
        ans = max(ans, cnt);
    }

    cout << ans;

    return 0;
}