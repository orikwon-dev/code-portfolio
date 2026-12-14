#include <iostream>

using namespace std;

int n;
int x[20], y[20];
int answer_count = 0;
int line_x[3] = {-1,-1,-1};
int line_y[3] = {-1,-1,-1};

void batch_lines(int line_index){
    if(line_index >= 3){
        bool all_passed = true;
        for(int i=0; i<n; ++i){
            bool passed = false;
            for(int j=0; j<3; ++j){
                if(line_x[j] == x[i] || line_y[j] == y[i]){
                    passed = true;
                    break;
                } 
            }
            if(passed == false) {
                all_passed = false;
                break;
            }
        }
        if(all_passed) answer_count++;
        return;
    }

    for(int i=0; i<=10; ++i){
        line_x[line_index] = i;
        line_y[line_index] = -1;
        batch_lines(line_index+1);
        line_x[line_index] = -1;
        line_y[line_index] = -1;
    }

    for(int i=0; i<=10; ++i){
        line_x[line_index] = -1;
        line_y[line_index] = i;
        batch_lines(line_index+1);
        line_x[line_index] = -1;
        line_y[line_index] = -1;
    }
}

int main() {
    cin >> n;

    for (int i = 0; i < n; i++) {
        cin >> x[i] >> y[i];
    }

    batch_lines(0);
    if(answer_count > 0) cout << 1;
    else cout << 0;

    return 0;
}