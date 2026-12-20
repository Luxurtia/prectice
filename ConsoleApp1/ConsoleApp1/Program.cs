/*
 * int num1 = 7;
int num2 = 2;

int dan = 2;
Console.WriteLine(dan * 1);
Console.WriteLine(dan * 2);
Console.WriteLine(dan * 3);
Console.WriteLine(dan * 4);
Console.WriteLine(dan * 5);
Console.WriteLine(dan * 6);
Console.WriteLine(dan * 7);
Console.WriteLine(dan * 8);
Console.WriteLine(dan * 9);
*/

// 대입 연산자
/*
    a += 5 => a = a + 5
    a -= 5 => a = a - 5
    a *= 5 => a = a * 5
    a /= 5 => a = a / 5
    a %= 5 => a = a % 5


int num = 100;
num += 20;
Console.WriteLine(num);
num -= 30;
Console.WriteLine(num); 
*/

// 증감 연산자(++ or --)
/*
    전위 증감 연산자 ++a
    후의 증감 연산자 a++

    int a = 5;
    Console.WriteLine(a++);    // =5  값을 사용한 후 증감 처리
    Console.WriteLine(a);      // =6

    int b = 5;
    Console.WriteLine(++b);    // =6 증감 처리를 한 후에 값을 처리
    Console.WriteLine(b);      // =6 

    int c = 5;
    Console.WriteLine(c--);    // =5  값을 사용한 후 증감 처리
    Console.WriteLine(c);      // =4

    int d = 5;
    Console.WriteLine(--d);    // =4 증감 처리를 한 후에 값을 처리
    Console.WriteLine(d);      // =4
*/

// 주석
/*
    코드의 사용버이나 개념을 메모할때 
    너무 많거나 적으면 문제
    가능한 이름으로 표현하되 할 수 없는것을 주석으로 설명

    ex)
    int monster_hp = 100;
    
    // 몬스터 마다 구분을 위한 ID값 수정 x (<- 이럴때 사용)
    int monster_Id = 1;

    // <- 한줄
    // /* <- 여러줄 주석 
    
    단축키 
        ^/
        ^ + C + K   선택 영역 전체 주석
        ^ + U + K   선택 영역 전체 주석 해제
 */

// 비교 연산자
//  ㄴ 두 개 이상의 값을 비교하여 bool 값을 반환하는 연산자
/*
    bool =>  Ture, False

    ## ==과 = 차이
       == => 비교 연산자 
        = => 대입 연산자

    ==          같다
    !=          같지 않다
    <, >        작다 or 크다
    <=, >=      작거나 같다 or 크거나 같다
    
    int age = 30;
    bool result = age > 30;
    Console.WriteLine(result);

    int hp = 100;
    bool isPinch = hp - 70 > 30;
*/

// 논리 연산자
//  ㄴ bool 값을 통하여 새로운 bool 값을 만들어 낸다
/*
    && : 그리고, 앞 뒤 조건이 모두 참일때
    || : 또는, 둘중 하나라도 참일때
    ! : 아니다, 뒤에 오는 것이 거짓일때

bool isOld = true;
bool isStudent = false;
bool result = isOld && isStudent;
Console.WriteLine(result);

bool result2 = isOld || isStudent;
Console.WriteLine(result2);

bool result3 = !isOld;
Console.WriteLine(result3);

*/

// 연산자 우선순위
/*
    1. !, ++, --
    2. *, /, %
    3, +, -
    4. <, >, <=, >=
    5. ==, !=
    6. &&
    7. ||
    8. =, += 대입
*/

// 아스키 코드값
/*
    char => 문자 하나를 저장하는 변수 UTF-16코드 단위의 1개(2바이트, 0 ~ 65,535)를 저장

    char a = 'A';
    char k = '가';        // 한글도 한 글자 저장 가능
    char u = '\u0041';    // 유니코드로 'A'
    char n = '\n';        // 줄바꿈 같은 이스케이프 문자
*/

// 형변환
/*
    ## 묵시적 변환   작은 범위 -> 큰 범위   값이 짤릴 이유가없음 그냥 변환(데이터 손실이 없을 때)
    int small = 5;
    long big = small;

    ## 명시적 변환(캐스팅)   큰 범위 -> 작은 범위   값이 짤릴 수 도 있음 명시적 변환
    long huge = 300;
    int n = (int)huge

    double d = 3.99;
    int i = (int)d;          // 3 (소수점 버림, 반올림 아님)

    long big = 5_000_000_000;
    int x = (int)big;        // 705032704 ← 범위를 넘어서 값이 깨짐

    int n = 66;
    char c = (char)n;        // 'B'

    float f = (float)3.14;   // double → float

    ## 오버 플로우(변수의 범위를 넘어서 음수로 변환되버림)
        ㄴ 오류를 띄우지 않음
        long big = 5_000_000_000;
        int x = checked((int)big);  => checked를 써야 OverFlowException이 나옴

    ## 문자열 <-> 숫자   일반적인 캐스팅으로는 바꿀수 없음
        
    # 숫자 -> 문자열
    int score = 100;
    string s1 = score.ToString();     // "100"
    string s2 = $"점수: {score}";     // 문자열 보간
    string s3 = 3.14159.ToString("F2"); // "3.14" (소수점 2자리)

    # 문자열 -> 숫자
    int.Parse("123")	            예외 발생	형식이 확실할 때
    int.TryParse("123", out int n)	false 반환	사용자 입력에 가장 추천
    Convert.ToInt32("123")	        예외 발생	null이면 0을 반환


    char a = 'A';
    int numberA = (int)a;
*/

// 부동 소수점
//  ㄴ 소수점 위치가 고정되지 않고 움직이는 방식으로 실수를 저장하는 방법
/*
    
    float   4byte  06~09자리  f(접미사)
    double  8byte  15~17자리 d
    decimal 16byte 28~29자리 m

    float f = 3.14f;
    double d = 3.14; (기본이 double이여서 생략)
    decimal m = 3.14m;
    
    정수는 정상적으로 기재하지만 소수점은 그럴수없음
    (10진수) 1.2 * 10^8 = 120,000,000 인것 처럼
    (2진수)  1.101 * 2^2 = 110.1 임

    6.5 => 110.1(2진수) => 1.101 * 2^2

    ####### 0.1을 2진수로 바꾸면 0.0001100110011.... 으로 무한소수가 되어 근삿값으로 저장됨
    double a = 0.1 + 0.2;
    Console.WriteLine(a == 0.3);   // False
    Console.WriteLine(a.ToString("R")); // 0.30000000000000004

    decimal b = 0.1m + 0.2m;
    Console.WriteLine(b == 0.3m);  // True (decimal은 10진수라 정확)
    
    ##### 그래도 비교할때는 == 으로 비교하면 오류남
        ㄴ 게임등에서 이동할때 특정 지점에 도착했지만 미세한 오차로 인식을 못하는 경우가 있어 == 사용 금지
    double x = 0.1 + 0.2;
    double y = 0.3;

    bool same = Math.Abs(x - y) < 1e-9;   // True

    ## 특수 값(0등) 으로 나누어도 예외가 나지 않음
    double p = 1.0 / 0;     // ∞ (double.PositiveInfinity)
    double n = -1.0 / 0;    // -∞ (double.NegativeInfinity)
    double nan = 0.0 / 0;   // NaN (Not a Number)

    Console.WriteLine(nan == nan);        // False ← NaN은 자기 자신과도 다름!
    Console.WriteLine(double.IsNaN(nan)); // True  ← 이렇게 확인해야 함

    #### 형변환
    double d = 3.99;
    int i = (int)d;               // 3  ← 반올림이 아니라 소수점 아래를 버림
    int r = (int)Math.Round(d);   // 4

    int big = 123456789;
    float f = big;                // 123456792 ← 정밀도 부족으로 값이 바뀜
*/

// 문자열
/*
    string name = "hello";
    char first = name[0];

    name[0] = 'H';  => string은 읽기 정용이라고 오류남
    
    ## ToUpper()
    string name = "hello";
    name.ToUpper();                // 결과를 아무도 안 받음
    Console.WriteLine(name);       // hello  그대로

    string upper = name.ToUpper(); // 새 문자열을 받음
    Console.WriteLine(upper);      // HELLO
    Console.WriteLine(name);       // hello  원본은 여전히 그대로

    ## 대입 연산자
    name += "world"
    Console.WriteLine(name); => helloworld

    name -= "world"는 안됨

    name += 10; => 자연스럽게 "10"이라는 문자가 추가된다
*/

// 문자열 포멧
//  ㄴ 원하는 형태로 문자열 가공
/*
    ${} => 문자열 보간 
    문자열 내에 $"{}"를 사용하여 변수 혹은 다른 값을 넣어서 문자열로 사용가능
 
    stirng age = 10 + "살"   => 지루하고 현학적임

    string age = $"{10}살"   => 확실함
*/

// if 조건문
/*
    int hp = 30;

    if(hp <= 50)    => 조건
    {
        // 조건이 참일때 실행할 코드
        Console.WriteLine("체력이 절반 이하입니다")
    }
    else
    {
        // 조건 이외의 상황일때 실행할 코드
        Console.WriteLine("체력이 절반 이상입니다")
    }

    ## 점수가 90 이상이면 A, 80이상 B, 70이상 C, 60이상 D, 나머지 F

    int score = 77;

    if(score >= 90)
    {
        Console.WriteLine("A학점")
    }
    else if(score >= 80)
    {
        Console.WriteLine("B학점")
    }
    ....

*/

// switch 문
//  하나의 값을 여러 조건과 비교해서 조건에 맞다면 코드를 실행하고 이후 다른 조건은 비교하지 않는 문법
/*
int day = 3;

switch(day)
{
    case 1:
        Console.WriteLine("월요일");
        break;
    case 2:
        Console.WriteLine("화요일");
        break;
    case 3:
        Console.WriteLine("수요일");
        break;
    default:                                // 일치하는 case가 없을 경우 사용되는 코드
        Console.WriteLine("404 unfound");
        break;
}
*/

// const와 enum
/*
    const, enum => 상수 

    ## const
    선언시 값을 넣고 절대 바꿀 수 없는 상수
    
    const int MaxHp = 100;
    MaxHp = 200;   // 컴파일 에러! 상수는 바꿀 수 없음

    규칙 
    1. 선언과 동시에 값을 넣어야 됨
    2. 값은 컴파일시 상수여야함
        const int C = 10 * 2;              // OK (계산식도 상수면 가능)
        const int D = Random.Range(0, 10); // 에러 (실행해야 알 수 있는 값)

    ## enum(열거형)
        ㄴ 상수들을 묶은 하나의 리스트
        ㄴ 숫자에 이름을 붙이고 싶을때

    enum Weapon
    {
        Sword,   // 0
        Bow,     // 1
        Staff    // 2
    }

    Weapon myWeapon = Weapon.Bow;

    if (myWeapon == Weapon.Bow)
    {
        Console.WriteLine("활 장착");
    }

    조건
    1. 기본적으로 int, 0에서 시작하는 정수 값 지정도 가능함
    2. 내부 타입도 변경가능
    3. 단, 정의 되지 않은 숫자가 들어가도 에러발생하지 않음

enum Menu
{
    Dinner,     = 0
    Food,       = 1
    Drinking,   = 2
}

int menu = 2;

switch ((Menu)menu) // switch(주어진 값)
{
    case Menu.Dinner: // case (조건값)
        Console.WriteLine("저녁 메뉴입니다.");
        break;
    case Menu.Food:
        Console.WriteLine("음식 메뉴입니다.");
        break;
    case Menu.Drinking:
        Console.WriteLine("음료 메뉴입니다.");
        break;
    default:
        Console.WriteLine("존재하지 않는 메뉴입니다.");
        break;
}
*/


// Console에서 값을 읽는법 
/*
string input = Console.ReadLine();  
Console.WriteLine($"입력받은 값 : {input}");
*/

// 데이터 변환
/*
    ## string -> int

    // int.Parse("문자") '문자'에 들어가는 문자가 숫자로 변환될 수 없다면 에러
    int num = int.Parse("123"); 
*/


// 문제 1
// 점수를 입력 받고 그에 맞는 성적을 출력
// 90 a, 80 b, 70 c , 60 d, 나머지 f
/*
string score = Console.ReadLine();

if (score == "")
{
    Console.WriteLine("점수를 입력하세요");
    return;
}

int realscore = int.Parse(score);

if (realscore >= 90)
{
    Console.WriteLine("A학점");
}
else if (realscore >= 80)
{
    Console.WriteLine("B학점");
}
else if (realscore >= 70)
{
    Console.WriteLine("C학점");
}
else if (realscore >= 60)
{
    Console.WriteLine("D학점");
}
else
{
    Console.WriteLine("F학점");
}
*/

// 반복문
//  ㄴ 조건이 참일 경우 특정 코드를 반복해서 실행하는 문법
// 조건 => true or false
/*
    ## while(조건)
        ㄴ 이때 조건은 반드시 bool 형식
    
    int i = 1;
    while (i <= 5)
    {
        Console.WriteLine(i);
        i++;
    }

    int count = 0;
    while(count < 5)
    {
        if(count == 4)
        {
            break;
        }
        count++;

        if(count % 2 == 1)
        {
            continue;   // 이 밑의 코드들은 전부 실행하지 않고 다시 조건부터 검사하는 키워드+
        }

        Console.WriteLine(count);
    }

    // 무한 루프
    while(true)     // 조건이 항상 true여서 반복이 끝나지 않음
    {
        Console.WriteLine(count++);
    }

    int number = 10;
    while(number <= 9)
    {
        Console.WriteLine("Hello World");
    }
    
    ㄴ 이럴 경우 당연하지만 값이 나오지 않음
    ㄴ 이럴 경우 사용하는게 아래의 do-while 문

    ## do-while
        조건을 나중에 검사하여 최소 한번의 실행은 보장
    
    int i = 10;

    do
    {
        Console.WriteLine(i);
        i++;
    } while (i <= 5);
    
    입력을 받기에 사용하기 좋음

    int score;
    string input;

    do
    {
        Console.Write("점수 입력 (0~100): ");
        input = Console.ReadLine();
    } while (!int.TryParse(input, out score) || score < 0 || score > 100);

    Console.WriteLine($"입력한 점수: {score}");

    ## for(조건)
    // int i는 카운팅 할 변수 선언 및 할당 -> 기존 변수를 가져와도됨
    // i < 10 -> 조건 true일경우만 반복
    // i++ 후처리 반복이 될때마다 카운트 값의 처리방법

    for (int i = 0; i < 10; i++)
    {
        if (i == 0) break;
        Console.WriteLine(i);
    }

    for (int i = 10; i > 0; i += 2)
    {
        if (i == i*5) break;
        Console.WriteLine(i);
    }

Console.WriteLine("구구단 출력하기");
Console.WriteLine("단 수를 입력해 주세요");
string input = Console.ReadLine();
int n = int.Parse(input);

Console.WriteLine($"{n}단 출력");

for(int i = 1; i < 10; i++)
{
    Console.WriteLine(n * i);
}

// 구구단 전체 출력
for (int s = 1; s < 10; s++)
{
    Console.WriteLine($"{s}단 출력");
    for(int i = 1;i < 10; i++)
    {
        Console.WriteLine(s * i);
    }
}
*/

// 구구단 출력 예제
// 구구단 프로그램에 오신걸 환영합니다
// 구구단을 실행하고싶으시면 1. 종료하고싶다면 0번 입력

// 다시 구구단 프로그램에 오신걸 환영합니다 부터 출력해서 다시 처음부터

/*
Console.WriteLine("구구단 프로그램에 오신걸 환영합니다.");
Console.WriteLine("실행하고 싶으시면 1, 종료하고싶으시면 0번을 입력하세요");
int end = int.Parse(Console.ReadLine());

switch (end)
{
    case 0:
        break;
    case 1:
        Console.WriteLine("구구단 출력하기");
        Console.WriteLine("단 수를 입력해 주세요");
        string dan = Console.ReadLine();
        int aa = int.Parse(dan);

        Console.WriteLine($"{dan}단 출력");

        for (int i = 1; i < 10; i++)
        {
            Console.WriteLine(aa * i);
        }
        break;
}

//클로드 수정버전
Console.WriteLine("구구단 프로그램에 오신걸 환영합니다.");

while (true)
{
    Console.WriteLine();
    Console.WriteLine("실행: 1, 종료: 0");

    if (!int.TryParse(Console.ReadLine(), out int menu))
    {
        Console.WriteLine("숫자를 입력하세요.");
        continue;
    }

    if (menu == 0)
    {
        Console.WriteLine("프로그램을 종료합니다.");
        break;              // while 탈출
    }

    if (menu != 1)
    {
        Console.WriteLine("0 또는 1만 입력하세요.");
        continue;
    }

    Console.Write("단 수를 입력해 주세요 (2~9): ");
    if (!int.TryParse(Console.ReadLine(), out int dan) || dan < 2 || dan > 9)
    {
        Console.WriteLine("2~9 사이의 숫자를 입력하세요.");
        continue;
    }

    Console.WriteLine($"--- {dan}단 ---");
    for (int i = 1; i <= 9; i++)
    {
        Console.WriteLine($"{dan} x {i} = {dan * i}");
    }
}


// 선생님 버전


bool play = true;
do
{
    Console.WriteLine("구구단 프로그램");
    Console.WriteLine("실행을 원하면 1, 종료는 0");
    Console.WriteLine("입력 : ");
    string exit = Console.ReadLine();
    int exitValue = int.Parse(exit);

    switch (exitValue)
    {
        case 0:
            play = false;
            break;
        case 1:
            Console.WriteLine("구구단 출력하기");
            Console.WriteLine("단 수를 입력해 주세요");
            string dan = Console.ReadLine();
            int aa = int.Parse(dan);

            Console.WriteLine($"{dan}단 출력");

            for (int i = 1; i < 10; i++)
            {
                Console.WriteLine(aa * i);
            }
            break;
        default:
            Console.WriteLine("뭐하노");
            break;
    }
}
while (play);
*/

// Debuging
// 코드의 흐름을 따라서 버그의 원인을 찾아서 수정하느 과정
/*
    ### 디버깅 방법 
    1. Break : 내가 원하는 코드라인에 Break를 걸어서 멈추게 하는것
        ㄴ 왼쪽에 회색 영역을 눌러서 빨간색 띄우면 거기서 break걸림
        ㄴ f11 : 코드를 한 줄씩 따라 갈 수 있음        
        ㄴ f10 : 코드를 실행단위(프로시저)단위로 넘어감
    2. 조사식 : 사용되는 변수의 메모리 값을 추적할 수 있다
        ㄴ 중단점을 사용하여 프로그램이 작동중인 상황에서 상단 디버그 -> 창 -> 조사식
*/

// 이중 반복문
/*
for(int row = 1; row <= 2; row++)
{
    for(int col = 1; col <= 3; col++)
    {
         Console.Write("*");
    }
    Console.WriteLine();
}

// 1~20단
for(int row = 1; row <=20; row++)
{
    Console.WriteLine($"{row}단");

    for(int col = 1; col <=9; col++)
    {
        Console.WriteLine($"{row} x {col} = {row * col}");
    }
    Console.WriteLine();
}

// 직각삼각형
int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int i = 1; i <= n; i++)
{
    for(int j = 1; j <= i; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// 반대방향 직각삼각형
int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int i = 1; i <= n; i++)
{
    for(int j = n; j > i; j--)
    {
        Console.Write(" ");
    }
    for(int k = 1; k <= i; k++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// 역방향 역직각삼각형
int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int i = n; i >= 1; i--)
{
    for(int j = 1; j <= n-i; j++)
    {
        Console.Write(" ");
    }
    for(int k = 1; k <= i; k++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// 별 피라미드
int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int i = 1; i <= n; i++)
{
    for(int k = 1; k <= n-i; k++)
    {
        Console.Write(" ");
    }
    for(int j = 1; j <= 2*i-1; j++)
    {
        Console.Write("*");
    }
        Console.WriteLine();
}

// 역 피라미드
int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int i = 0; i <= n; i++)
{
    for(int j = 0; j < i; j++)
    {
        Console.Write(" ");
    }

    for(int k = 2*(n-i)-1; k >=1 ; k--)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}

// 다이아형
int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int i = 1; i <= n-1; i++)
{
    for(int k = 1; k <= n-i; k++)
    {
        Console.Write(" ");
    }
    for(int j = 1; j <= 2*i-1; j++)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
for(int l = 0; l <= n; l++)
{
    for(int a = 0; a < l; a++)
    {
        Console.Write(" ");
    }
    for(int s = 2*(n-l)-1; s>=1; s--)
    {
        Console.Write("*");
    }
    Console.WriteLine();
}
*/


// ### 자료구조 

// 배열(Array)
//  ㄴ 같은 타입의 값 여러개를 하나의 이름으로 묶어서 번호(index)로 접근하는 자료 구조
/*
    bool[] bools = new bool[5]
    char[] chars = new char[5]
    float[] floats = new float[5]
    double[] doubles = new double[5]
    string[] strings = new string[5]

    특징
    1. 하나의 배열에는 같은 타입만 들어가는 것이 가능
    2. 만들때 정한 크기 변경불가
    3. 인덱스는 0부터
    4. 값이 붙어서 저장됨
    5. 기본값은 0 or false or null 로 채워짐
    6. 보통 반복문과 같이 사용됨

// 1. 크기만 정해서 만들기 (전부 0)
int[] a = new int[5];

// 2. 값을 바로 넣어서 만들기
int[] b = new int[] { 85, 90, 72 };
int[] c = { 85, 90, 72 };            // 가장 짧은 형태

// 접근 / 수정
Console.WriteLine(c[0]);   // 85
c[1] = 95;                 // 두 번째 값 수정

// 길이
Console.WriteLine(c.Length);   // 3

int[] scores = new int[5];

scores[0] = 852;
scores[1] = 78946;
Console.WriteLine(scores[0]);
Console.WriteLine(scores.Length);

for(int i = 0; i < scores.Length; i++)
{
    Console.Write(scores[i] + " ");
}
*/

// 배열 예제
/*
int n = int.Parse(Console.ReadLine());
int[] scores = new int[n];
for (int i = 0; i < n; i++)
{
    scores[i] = int.Parse(Console.ReadLine());
}

// 여기에 코드를 작성하세요
float sum=0;
for(int j = 0; j < n; j++)
{
    sum += scores[j];
}

float averge = sum / n;

Console.WriteLine($"합계: {sum}");
Console.WriteLine($"평균: {averge}"); 
*/

// 이차원 배열
//  ㄴ 행과 열로 이루어지 표형태의 배열
/*
int[,] map = new int[2, 3];
    
          열0  열1  열2
행 0  [   0    0    0  ]
행 1  [   0    0    0  ]

int[,] map = new int[3, 4]
{
    { 1, 2, 3 },
    { 4, 5, 6 }
};
          열0  열1  열2
행 0  [   1    2    3  ]
행 1  [   4    5    6  ]


# .length

int[,] c = new int[2, 3];

c.Length;          // 6  (2 × 3, 전체 칸 수)
c.GetLength(0);    // 2  (행 수)
c.GetLength(1);    // 3  (열 수)
c.Rank;            // 2  (차원 수)

// 이차원 배열의 모든 값 출력
for (int r = 0; r < map.GetLength(0); r++)       // 행
{
    for (int c = 0; c < map.GetLength(1); c++)   // 열
    {
        Console.Write(map[r, c] == 1 ? "#" : ".");
    }
    Console.WriteLine();
}
*/

// 가변 배열
/*
// vs int [][] -> 가변 배열

int[,] (직사각형)        int[][] (가변)
[1][2][3]                [1]
[4][5][6]                [1][2]
[7][8][9]                [1][2][3]


// 생성시
// 가변 배열: 바깥 배열을 만들고, 행을 하나씩 따로 만들어야 함

int[][] b = new int[3][];
for (int i = 0; i < b.Length; i++)
{
    b[i] = new int[4];      // 이 줄을 빼먹으면 b[i]가 null
}


// 값 입력
int[][] b =
{
    new int[] { 1 },
    new int[] { 2, 3 },
    new int[] { 4, 5, 6 }
};

// 출력시
b[1][2] = 5;     // 가변: 대괄호 두 번

b.Length;           // 3  (행 수만)
b[0].Length;        // 0번 행의 길이 (행마다 다를 수 있음)

// 특징
    1. 가변 배열이 접근 속도가 이차원 배열보다 빠름
    2. 메모리 효율 역시 일반적으로는 가변배열이 좋음
        ㄴ 단 일반적으로는 체감 힘듬

    int[,]는 칸 전체가 한 덩어리라 관리가 단순해요.
    int[][]는 행마다 별도 객체라서 객체 수만큼 오버헤드가 붙어요.
 
*/

// 이차원배열 예제
/*
5×5 던전 맵 map을 채우세요. 플레이어 위치 (pr, pc)와 몬스터 위치 (mr, mc)가 주어집니다(행, 열 순서, 0부터).

빈칸은 플레이어는 P, 몬스터는 M
둘이 같은 칸이면 전투 중이라 X
입력은 네 줄로 플레이어 행, 플레이어 열, 몬스터 행, 몬스터 열 순서입니다. 
네 값을 pr, pc, mr, mc에 담는 코드는 시작 코드에 있습니다. 다 채운 맵은 한 행을 한 줄로, 5줄 출력합니다.

int pr = int.Parse(Console.ReadLine());
int pc = int.Parse(Console.ReadLine());
int mr = int.Parse(Console.ReadLine());
int mc = int.Parse(Console.ReadLine());

char[,] map = new char[5, 5];

// 여기에 코드를 작성하세요
for(int a = 0; a < map.GetLength(0); a++)
{
    for(int b = 0; b < map.GetLength(1); b++)
    {
        map[a, b] = '.';
    }
}

map[pr, pc]='P';
map[mr, mc]='M';

if(pr == mr && pc == mc)
{
    map[pr, pc]='X';
    map[mr, mc]='X';
}
for(int i = 0; i < map.GetLength(0); i++)
{
    for(int j = 0; j < map.GetLength(1); j++)
    {
        Console.Write(map[i,j]);
    }
    Console.WriteLine();
}

// 쌤 버전
// 여기에 코드를 작성하세요
bool isBattle = (pr == mr && pc == mc); // 전투중인지

for (int row = 0; row < map.GetLength(0); row++)
{
    for (int col = 0; col < map.GetLength(1); col++)
    {
        char temp = '.';

        if (isBattle) // 전투중이면 
        {
            // 플레이어 위치로 X 표시, 몬스터는 플레이어 위치랑 같으므로 생략
            if (row == pr && col == pc)
            {
                temp = 'X';
            }
        }
        else
        {
            if (row == pr && col == pc)
            {
                temp = 'P';
            }
            else if (row == mr && col == mc)
            {
                temp = 'M';
            }
        }
        map[row, col] = temp;
    }
}

for (int row = 0; row < map.GetLength(0); row++)
{
    for (int col = 0; col < map.GetLength(1); col++)
    {
        Console.Write(map[row, col]);
    }
    Console.WriteLine();
}

*/

// List
//  ㄴ 크기가 자유롭게 늘어나고 주는 배열 => 가변 배열
//     추가와 삭제가 자유로운 배열
//  ㄴ 사용시 using System.Collections.Generic; 필요
/*
기본 Capacity(용량)는 4칸이고 용량이 다찼을때 새로운 값이 들어오면 두배씩 용량을 늘림


List<int> nums = new List<int>();              // int를 담는 리스트
List<string> names = new();                    // 짧게 쓰기 (C# 9 이상)
List<int> a = new List<int>();                 // 빈 리스트
List<int> b = new List<int> { 10, 20, 30 };    // 값을 넣어서
List<int> c = new List<int>(b);                // 다른 컬렉션 복사
List<int> d = new List<int>(100);              // 용량 미리 확보 (성능용)

## 기능
List<int> list = new List<int> { 10, 20, 30 };

list.Add(40);            // 맨 뒤에 추가 → 10 20 30 40
list.Insert(1, 15);      // 1번 자리에 삽입 → 10 15 20 30 40
list.Remove(20);         // 값 20을 찾아 삭제 (첫 번째 하나만)
list.RemoveAt(0);        // 0번 인덱스 삭제
list.Clear();            // 전부 삭제
list.Contains(10)        // true -> 해당 값의 유무

list[0] = 99;            // 인덱스로 읽기/쓰기 (배열처럼)
int n = list.Count;      // 개수 (배열의 Length에 해당)

// for: 인덱스가 필요할 때 (Length 대신 Count!)
for (int i = 0; i < list.Count; i++)
{
    Console.WriteLine(list[i]);
}

// 조건으로 다루기
List<int> nums = new List<int> { 1, 2, 3, 4, 5, 6 };

nums.RemoveAll(x => x % 2 == 0);              // 짝수 삭제 → 1 3 5
int firstBig = nums.Find(x => x > 2);         // 3
List<int> big = nums.FindAll(x => x > 1);     // 3 5
bool any = nums.Exists(x => x == 5);          // true


List<int> ints = new List<int>() {1, 2, 3, 4, 5, 6, 7, 8, 9};

for(int i = 0; i < ints.Count; i++)
{
    if (i == 5) ints.Remove(3);
    Console.WriteLine($"{i}번째 : {ints[i]}");    

    ### for문 돌고 있을때 List 건들면 인덱스가 밀리거나 땡겨지면서 의도치 않은 값들이 출력되거나 생략됨
}

필드에서 전체 공격을 했을때 몬스터 처리를 반복문 중에 처리를 했을경우 데미지가 들어가지 않거나 한번더 들어갈 수 있음
ㄴ 이경우 List 순회를 역방향으로 돌리면 해결됨
*/

// List 예제
/*
가방 리스트 bag에서 상점에 판 아이템 sold를 하나만 빼고 남은 아이템을 출력하세요.

sold가 가방에 있으면 {아이템} 판매를 출력하고 하나만 뺍니다. 없으면 {아이템} 없음을 출력합니다.
이어서 남은 아이템을 넣은 순서대로 한 줄에 하나씩 출력합니다. 가방이 비었으면 빈 가방을 출력합니다.
입력 첫 줄은 아이템 수 n, 다음 n줄은 아이템 이름, 마지막 줄은 판 아이템입니다. 시작 코드가 bag, sold에 담습니다.

int n = int.Parse(Console.ReadLine());
List<string> bag = new List<string>();
for (int i = 0; i < n; i++)
{
    bag.Add(Console.ReadLine());
}
string sold = Console.ReadLine();

// 여기에 코드를 작성하세요
if (bag.Remove(sold))
{
    Console.WriteLine($"{sold} 판매");
}
else
{
    Console.WriteLine($"{sold} 없음");
}

if(bag.Count <= 0)
{
    Console.WriteLine("빈 가방");
}
else
{
    for(int k = 0; k < bag.Count; k++)
    {
        Console.WriteLine(bag[k]);
    }
}
*/

// foreach
//  ㄴ 배열 List등의 요소를 처음부터 끝까지 하나씩 꺼내서 처리하는 반복문
//     인덱스를 직접적으로 관리하지 않아도 돼서 for보다 간단하고 실수가 적음
//     순회중 값수정 불가
/*

## 쓰는 법

foreach (타입 변수 in 컬렉션)
{
    // 변수에 요소가 하나씩 들어옴
}
------------------------------------
int[] scores = { 85, 90, 72 };

foreach (int s in scores)
{
    Console.WriteLine(s);   // 85, 90, 72
}
------------------------------------
List<string> names = new List<string> { "철수", "영희" };

foreach (string name in names)
{
    Console.WriteLine($"{name}님");
}
------------------------------------
## for: 인덱스를 직접 관리
for (int i = 0; i < scores.Length; i++)
{
    Console.WriteLine(scores[i]);
}

## foreach: 값만 바로 꺼냄
foreach (int s in scores)
{
    Console.WriteLine(s);
}

	                for	                 foreach
인덱스	            있음 (i)	         없음
범위실수 (<= 등)	생길 수 있음	     없음
요소 수정	        가능 (arr[i] = ...)	 불가
순회 중 추가/삭제	가능하지만 위험	     예외 발생
역순, 건너뛰기	    가능	             불가

*/

// 문자열 보간 (String Interpolation)
// ㄴ 문자열 내에 변수나 식의 값을 직접 끼워 넣는 문법
// ㄴ $""<= 이거
/*
2. 서식 지정: {값:서식}
서식	    예	                        결과
F2	        {3.14159:F2}	            3.14 (소수점 2자리)
N0	        {1234567:N0}	            1,234,567 (천 단위 쉼표)
D3	        {7:D3}	                    007 (최소 3자리, 0 채움)
P0	        {0.85:P0}                   85% (퍼센트)
X	        {255:X}	                    FF (16진수)
yyyy-MM-dd {DateTime.Now:yyyy-MM-dd}	2026-11-25

## string.Substring(몇번째부터, 몇개를) => 출력
string str = "Hello World";
string value1 = str.Substring(5);    // " World"
Console.WriteLine(value1);
string value2 = str.Substring(6, 2); // "or"
Console.WriteLine(value2);

## string.Split()
    문자열을 구분자 기준으로 잘라서 string[] 배열로 돌려주는 메소드

string line = "사과,바나나,포도";
string[] parts = line.Split(',');

Console.WriteLine(parts.Length);   // 3
Console.WriteLine(parts[0]);       // 사과
Console.WriteLine(parts[2]);       // 포도

"a,b,c".Split(',');                // 문자 하나
"a,b;c".Split(',', ';');           // 여러 문자 중 아무거나
"a--b--c".Split("--");             // 문자열 구분자 (.NET Core 2.0 이상)
"a b c".Split(' ');                // 공백
"a b c".Split();                   // 인자 없으면 공백류(스페이스, 탭, 줄바꿈)로 분리
*/

// hash
/*
    임의의 데이터를 정해진 크기의 숫자 또는 문자열로 바꾼 결과값

    입력      해시 함수       출력(해시값)
    "철수"    f()             8372615
    "adf..."  f()             1920473

## 성질
    - 같은 입력은 항상 같은 결과값
    - 출력 크기는 항상 일정
    - 해시 -> 원본 데이터는 어렵거나 매우 어려움
    - 서로 다른 입력이 같은 해시가 나올 수 있음

// Hashing
    ㄴ키를 헤시 함수에 넣어서 정해진 범위의 숫자로 바꾸는것

인덱스(저장위치) = 해시 값 % 배열 크기
    ㄴ 배열 크기가 10이고 "철수"의 해시 값이 8372615라면 8372615 % 10 = 5라서 5번 칸에 저장

// 적재율
    ㄴ 해시 테이블이 얼마나 찼는지 나타내는 비율
    ㄴ 높을 수록 해시충돌이 많아져서 느려짐
    ㄴ 낮다면 충돌은 적지만 메모리를 낭비함

10칸에 5개	5 ÷ 10	0.5
10칸에 9개	9 ÷ 10	0.9
10칸에 15개 (체이닝 방식)	15 ÷ 10	1.5

## 리해싱(Rehashing)
    ㄴ 적재율이 정해 둔 한계를 넘으면 칸 수를 늘려(보통 2배) 모든 데이터를 다시 해싱해서 재배치


## 체이닝 방식
    ㄴ 해시충돌이 났을때 같은 칸에 여러 데이터를 연결 리스트처럼 이어서 저장하는 방식

"철수" → 해시 → 3번 칸
"영희" → 해시 → 1번 칸
"민수" → 해시 → 3번 칸   ← 철수와 충돌!
---------------------------------------------
버킷 0: (비어 있음)
버킷 1: [영희:85]
버킷 2: (비어 있음)
버킷 3: [철수:90] → [민수:72]     ← 같은 칸에 줄줄이 연결
버킷 4: (비어 있음)

추가
키를 해싱해서 버킷 번호를 구해요.
그 버킷의 연결 리스트 끝(또는 앞)에 붙여요.

검색
키를 해싱해서 버킷 번호를 구해요.
그 버킷의 연결 리스트를 처음부터 훑으면서 키가 같은 것을 찾아요.

체이닝에서는 적재율이 1을 넘을 수 있음 (10칸에 15개 → 평균 한 칸에 1.5개씩 연결)
한 칸에 평균 몇 개가 달려 있는지가 곧 적재율
적재율이 낮으면 대부분 칸이 0~1개라 바로 찾음 → O(1)
적재율이 높으면 한 칸의 줄이 길어져서 훑는 시간이 늘어남
최악의 경우 모든 키가 한 칸에 몰리면 연결 리스트 하나를 훑는 것과 같아서 O(n)임

## 개방 주소법
    ㄴ 충돌이 났을때 배열 안의 다른 빈 칸을 찾아서 저장하는 방법
    ㄴ 체이닝처럼 칸 밖에 연결 리스트를 달지 않고 오직 배열 하나 안에서 해결하는 것

검색: 해시로 계산한 칸부터 시작해서, 키가 같은 걸 찾을 때까지 같은 규칙으로 따라가요. 빈 칸을 만나면 "없다"고 판단해요.
    ㄴ 첫 칸 부터가 아닌 해시가 충돌한 칸부터 빈칸을 찾음

 - 삭제가 까다로움
    그래서 삭제하면 빈 칸이 아니라 "삭제됨" 표시(tombstone, 묘비)를 남겨요. 
    검색은 이 표시를 만나면 계속 진행하고, 삽입은 이 칸을 재사용해요. 
    표시가 많이 쌓이면 성능이 떨어져서 가끔 테이블을 다시 정리해야 해요.
*/

// HashTable
//  ㄴ key-value를 사용하여 데이터를 빠리게 찾는 자료구조
//  ㄴ key는 중복, null 불가
//     넣은 순서대로 나오는 경우가 많지만 보장되지는 않음
/*
1. 종류
Dictionary<K, V>	가장 많이 씀. 키-값 쌍, 제네릭이라 타입 안전
HashSet<T>	값만 저장, 중복 없는 집합 (앞에서 본 그것)
Hashtable	옛날 방식(비제네릭), 새 코드에서는 비추천

2. VS .json
	        해시 테이블 (Dictionary)	   JSON
정체	    메모리 안의 자료구조	       텍스트 형식 (데이터 교환 규격)
용도	    프로그램 실행 중 빠르게 검색   파일 저장, 서버와 데이터 주고받기
찾는 방식	해시 함수로 바로 접근	       글자일 뿐이라 읽어서 변환해야 사용 가능
키 타입	    int, string, enum 등 다양	   문자열만
값 타입	    지정한 타입 하나 (int 등)	   숫자, 문자열, 배열, 객체 등 섞어서 가능

JSON 텍스트를 읽어서 Dictionary로 바꾸고, 다시 JSON으로 저장하는 식

3. 문법
Dictionary<string, int> scores = new Dictionary<string, int>();   // 빈 사전
Dictionary<string, int> d2 = new();                               // 짧게 (C# 9 이상)

// 초기값과 함께
var d3 = new Dictionary<string, int>
{
    { "철수", 90 },
    { "영희", 85 }
};

// 인덱서 방식 초기화 (C# 6 이상)
var d4 = new Dictionary<string, int>
{
    ["철수"] = 90,
    ["영희"] = 85
};

scores.Add("민수", 72);     // 추가. 이미 있는 키면 ArgumentException
scores["민수"] = 80;        // 있으면 수정, 없으면 추가 (예외 없음)
scores["지수"] = 95;        // 새 키 추가

scores.TryAdd("철수", 100); // 없을 때만 추가, 성공하면 true (이미 있으면 false, 값 안 바뀜)

키가 이미 있다면
Add	            예외
dict[키] = 값	덮어씀
TryAdd	        아무것도 안 하고 false

// 읽기
int s = scores["철수"];    // 없는 키면 KeyNotFoundException!

// TryGetValue (가장 추천): 확인과 읽기를 한 번에
if (scores.TryGetValue("영희", out int score))
{
    Console.WriteLine(score);
}
else
{
    Console.WriteLine("없음");
}

// ContainsKey로 먼저 확인
if (scores.ContainsKey("영희"))
{
    Console.WriteLine(scores["영희"]);
}

// 없으면 기본값 (.NET Core 2.0 이상)
int v = scores.GetValueOrDefault("없는키", 0);
}

// 삭제
scores.Remove("철수");              // 키로 삭제, 성공하면 true
scores.Remove("철수", out int old); // 삭제하면서 값도 받기
scores.Clear();                     // 전부 삭제

// 확인/개수
scores.Count;                  // 개수 (속성이라 () 없음)
scores.ContainsKey("철수");    // 키가 있는지
scores.ContainsValue(90);      // 값이 있는지 (전부 훑어서 느림)

// 순회
// 키-값 쌍 전체
foreach (KeyValuePair<string, int> pair in scores)
{
    Console.WriteLine($"{pair.Key}: {pair.Value}");
}

// var + 분해 (C# 7 이상, 깔끔함)
foreach (var (name, score) in scores)
{
    Console.WriteLine($"{name}: {score}");
}

// 키만 / 값만
foreach (string key in scores.Keys) { }
foreach (int val in scores.Values) { }

// 정리
추가/수정	    dict[키] = 값
없을 때만 추가	dict.TryAdd(키, 값)
안전하게 읽기	dict.TryGetValue(키, out var v)
키 확인	        dict.ContainsKey(키)
삭제	        dict.Remove(키)
개수	        dict.Count
순회	        foreach (var (k, v) in dict)
기본값으로 읽기	dict.GetValueOrDefault(키, 기본값)

dict[키]로 읽기는 키가 없으면 예외이니, 확실하지 않을 때는 TryGetValue를 사용


Dictionary<string, int> prices = new Dictionary<string, int>();

prices.Add("포션", 50);
prices["검"] = 300;

// 순회
// for, while 불가
foreach(var price in prices)
{
    Console.WriteLine($"Key : {price.Key}, Value : {price.Value}");
}

// 요소 삭제
prices.Remove("포션"); // 그냥 삭제

bool hasKey = prices.ContainsKey("검");  // 키가 있는지 반환
bool hasValue = prices.ContainsValue(300);  // value가 있는지 반환

Console.WriteLine(hasKey);
Console.WriteLine(hasValue);
*/

// 해시 예제
/*

몬스터 N마리 잡았을때 그 골드의 합

int n = int.Parse(Console.ReadLine());
string[] kills = new string[n];
for (int i = 0; i < n; i++)
    kills[i] = Console.ReadLine();

// 여기에 코드를 작성하세요
var golds = new Dictionary<string, int>
{
    {"슬라임", 10},
    {"고블린", 30},
    {"오크", 50}
};

int sumGold = 0;
for (int k = 0; k < n; k++)
{
    if (golds.TryGetValue(kills[k], out int gold))
    {
        sumGold += gold;
    }
}

Console.WriteLine($"획득 골드 : {sumGold}");

// 주운 아이템의 합

int n = int.Parse(Console.ReadLine());
string[] picked = new string[n];
for (int i = 0; i < n; i++)
    picked[i] = Console.ReadLine();
string check = Console.ReadLine();

// 여기에 코드를 작성하세요
Dictionary<string, int> getItemList = new();

for(int k = 0; k < n; k++)
{
    if(!getItemList.ContainsKey(picked[k]))
    {
        getItemList.Add(picked[k], 1);
    }
    else
    {
        getItemList[picked[k]]++;
    }
}

if(getItemList.TryGetValue(check, out int count))
{
    Console.WriteLine($"{check} : {count}개");
}
else
{
    Console.WriteLine($"{check} : 없음");
}
 */


// Hashset<T>
//  ㄴ중복없이 값만 저장하는 집합(set) 컬렉션
//    기본 골자는 헤시테이블
/*
# 특징
    중복 불가
    순서없음 set[0]으로 접근 불가
    빠른 검색
    값만 저장(key-value아님)

## 기본 사용법
var set = new HashSet<string> { "사과", "배", "포도" };

bool added = set.Add("사과");       // false (이미 있어서 추가 안 됨)
bool added2 = set.Add("딸기");      // true  (새로 추가됨)
// add는 bool을 반환함

set.Contains("배");                 // true
set.Remove("배");                   // true (삭제 성공)
set.Count;                          // 개수
set.Clear();                        // 전부 삭제

set.Add("1");
set.Add("2");
set.Add("2");   // 이미 있으니 무시됨

Console.WriteLine(set.Count);   // 2

// 순회
foreach(string s in eat)
{
    Console.WriteLine(s);   // 순서는 보장되지 않음
}

// 집합 연산
var a = new HashSet<int> { 1, 2, 3, 4 };
var b = new HashSet<int> { 3, 4, 5, 6 };

a.UnionWith(b);       // 합집합 → 1 2 3 4 5 6 (a 자체가 바뀜)
a.IntersectWith(b);   // 교집합 → 공통 원소만 남음
a.ExceptWith(b);      // 차집합 → a에서 b의 원소 제거
a.SymmetricExceptWith(b);   // 둘 중 한쪽에만 있는 원소만

a.IsSubsetOf(b);      // a가 b의 부분집합인가
a.Overlaps(b);        // 겹치는 원소가 하나라도 있나
a.SetEquals(b);       // 두 집합이 같은가

// 사용시 copy해서 쓰는게 좋음
var copy = new HashSet<int>(a);
copy.IntersectWith(b);

// vs
	        List<T>	        HashSet<T>	    Dictionary<K,V>
중복	    허용	        불가	        키 중복 불가
순서/인덱스	있음	        없음	        없음
검색 속도	느림 (O(n))	    빠름 (O(1))   	빠름 (O(1))
저장	    값	            값	            키 + 값
용도	    순서 있는 목록	중복 제거,      존재 확인	키로 값 찾기


HashSet<string> visited = new HashSet<string>();

visited.Add("a.com");
visited.Add("b.com");

if(visited.Add("a.com"))
{
    Console.WriteLine("이미 방분한 URL입니다.");
}

visited.Remove("b.com");

Console.WriteLine(visited.Count);
Console.WriteLine(visited.Contains("c.com"));
*/

// hashset 예제
/*
    플레이어가 지나간곳이 movelog에 남고 첫방문일시 문구를 출력 마지막에 총 방문한곳의 수를 출력

int n = int.Parse(Console.ReadLine());
string[] moveLog = new string[n];
for (int i = 0; i < n; i++)
    moveLog[i] = Console.ReadLine();

// 여기에 코드를 작성하세요
var vil = new HashSet<string>();

for(int k = 0; k < n; k++)
{
    if(vil.Add(moveLog[k]))
    {
        vil.Add(moveLog[k]);
        Console.WriteLine($"{moveLog[k]} 첫 방문");
    }
}
Console.WriteLine($"방문한 지역 : {vil.Count}곳");
*/

// stack(스택)
//  ㄴ나중에 넣은 것이 가장 먼저 나오는 자료구조
//      = LIFO(Last In, First Out, 후입선출)
/*
연산	의미	                    C# 메서드
push	맨 위에 넣기	            Push(값)
pop	    맨 위를 꺼내고 제거	        Pop()
peek	맨 위를 보기만 (제거 안 함)	Peek()
개수	들어 있는 개수	            Count
비었는지		                    Count == 0

Stack<int> ints =new Stack<int> ();
ints.Push (1);
ints.Push (2);
ints.Push (3);

Console.WriteLine(ints.Pop());
Console.WriteLine(ints.Pop());

Console.WriteLine(ints.Peek());
Console.WriteLine(ints.Count);

^z가 대표적인 stack의 예시임
*/

// stack예제
/*
    게임에서 화면을 차례로 연뒤 뒤로가기를 몇번 눌렀을때 보이는 
    화면 출력

int n = int.Parse(Console.ReadLine());
string[] screens = new string[n];
for (int i = 0; i < n; i++)
    screens[i] = Console.ReadLine();
int backCount = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
Stack<string> view = new();

for(int k = 0; k < n; k++)
{
    view.Push(screens[k]);
}

for(int l = 0; l < backCount; l++)
{
    view.Pop();
}

if(view.Count == 0)
{
    Console.WriteLine("열린 화면이 없다");
}
else
{
    Console.WriteLine($"현재 화면 : {view.Peek()}");
}
*/

// Queue(큐)
//  ㄴ 먼저 넣은 값이 먼저 나오는 자료구조
//      =FIFO(First In First Out) 선입 선출
/*
연산	    의미	              C# 메서드
enqueue	    맨 뒤에 넣기	      Enqueue(값)
dequeue	    맨 앞을 꺼내고 제거	  Dequeue()
peek	    맨 앞을 보기만(제거x) Peek()
개수		                      Count
포함 확인		                  Contains(값)
전부 삭제		                  Clear() 

Queue<string> q = new Queue<string>();

q.Enqueue("철수");
q.Enqueue("영희");
q.Enqueue("민수");

Console.WriteLine(q.Peek());       // 철수 (보기만, 그대로 유지)
Console.WriteLine(q.Dequeue());    // 철수 (꺼냄)
Console.WriteLine(q.Dequeue());    // 영희
Console.WriteLine(q.Count);        // 1
*/

// Queue 예제
/*
    몬스터가 등장할때 배열에서 정해진 수만큼 등장시키고 그 다음
    차례 출력

int n = int.Parse(Console.ReadLine());
string[] monsters = new string[n];
for (int i = 0; i < n; i++)
    monsters[i] = Console.ReadLine();
int spawnCount = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
Queue<string> monster = new Queue<string> ();
for(int k = 0; k < n; k++)
{
    monster.Enqueue(monsters[k]);
}

for(int l = 0; l < spawnCount; l++)
{
    Console.WriteLine($"{monster.Dequeue()} 등장");
}

int countQu = monster.Count;
if(countQu <= 0)
{
    Console.WriteLine("대기 중인 몬스터가 없다");
}
else
{
    Console.WriteLine($"다음 몬스터 : {monster.Peek()}");
}
*/

// LinkedList - 연결 리스트
//  ㄴ 데이터를 노드로 만들어 각 노드가 앞 뒤 노들르 가리키며 연결된 컬렉션
//     각 노드는 값, 이전 노드, 다음 노드를 가지고 있음
/*
LinkedList<int> list = new LinkedList<int>();

list.AddLast(20);      // 맨 뒤에 추가 → 20
list.AddFirst(10);     // 맨 앞에 추가 → 10 20
list.AddLast(30);      // → 10 20 30

Console.WriteLine(list.First.Value);   // 10
Console.WriteLine(list.Last.Value);    // 30
Console.WriteLine(list.Count);         // 3 

LinkedListNode<int> node = list.Find(20);   // 값으로 노드 찾기 (없으면 null)

list.AddAfter(node, 25);      // 20 뒤에 → 10 20 25 30
list.AddBefore(node, 15);     // 20 앞에 → 10 15 20 25 30

list.Remove(20);              // 값으로 삭제 (첫 번째 하나만)
list.Remove(node);            // 노드로 삭제 (O(1))
list.RemoveFirst();           // 맨 앞 삭제
list.RemoveLast();            // 맨 뒤 삭제
list.Clear();

// 순회
foreach (int v in list)
{
    Console.WriteLine(v);
}

// 노드를 따라가며 순회 (앞 → 뒤)
for (var n = list.First; n != null; n = n.Next)
{
    Console.WriteLine(n.Value);
}

// 뒤 → 앞
for (var n = list.Last; n != null; n = n.Previous)
{
    Console.WriteLine(n.Value);
}

// vs List
                   List<T>	                    LinkedList<T>
내부 구조	       동적 배열	                이중 연결 노드
메모리	           연속	                        노드마다 따로 (흩어짐)
인덱스 접근 [i]	   가능, O(1)	                불가 (O(n))
맨 뒤 추가	       O(1) (가끔 확장 시 O(n))	    O(1)
맨 앞 추가/삭제	   O(n) (전부 밀어야 함)	    O(1)
중간 삽입/삭제	   O(n)	                        노드를 알면 O(1), 찾는 데 O(n)
값 검색	           O(n)	                        O(n)
메모리 사용	       적음	                        많음 (노드 객체 + 앞뒤 참조)
캐시 효율	       좋음	                        나쁨
가비지(GC)         부담	적음	                노드마다 객체라 많음
정렬	           Sort() 있음	                없음 (LINQ로 새로 만들기)
개수	           Count	                    Count

// 잘쓰지 않음 효율적인 측면에서 일반적으로 List가 더 좋긴함
*/


// 메서드(Method)
//  ㄴ 이름을 붙여 둔 코드 묶음 만들어두고 필요할때 호출해서 실행
/*
static void SayHello()
{
    Console.WriteLine("안녕하세요!");
}

SayHello();   // 호출 → 안녕하세요!
SayHello();   // 몇 번이든 재사용 

# 특징
중복 제거: 같은 코드를 여러 번 복사하지 않아도 돼요.
이름으로 의미 전달: CalculateDamage()처럼 읽기만 해도 무슨 일인지 알 수 있어요.
수정이 쉬움: 한 곳만 고치면 호출하는 모든 곳에 반영돼요.
코드 정리: 긴 코드를 기능별로 나눌 수 있어요.

# 구성 요소
반환 타입	int	결과로 돌려줄 값의 타입 (없으면 void)
이름	Add	호출할 때 쓰는 이름 (PascalCase 관례)
매개변수	(int a, int b)	받을 입력값 (없으면 ())
본문	{ ... }	실행할 코드
return	return a + b;	결과를 돌려주고 메서드 종료

int Add(int a, int b)
{
    return a + b;
}

Console.WriteLine(Add(10, 5));

## ref and out
둘 다 값 자체가 아니라 변수(의 주소)를 메서드에 넘기는 키워드

static void AddOne(int x)
{
    x += 1;              // 복사본만 바뀜
}

int a = 5;
AddOne(a);
Console.WriteLine(a);    // 5 (그대로)

---------------------------------------------------
static void AddOne(ref int x)
{
    x += 1;              // 원본이 바뀜
}

int a = 5;
AddOne(ref a);           // 호출할 때도 ref를 써야 함
Console.WriteLine(a);    // 6

--------------------------------------------------------------------
static void Divide(int a, int b, out int quotient, out int remainder)
{
    quotient = a / b;      // 메서드 끝나기 전에 반드시 값을 대입해야 함
    remainder = a % b;
}

Divide(17, 5, out int q, out int r);   // 호출할 때 변수 선언도 가능
Console.WriteLine($"{q} {r}");          // 3 2


// out
메서드가 결과를 밖으로 내보내는 통로 return은 하나의 값을 반환하지만
out 여러개 가능 bool과 값을 같이 돌려주는 패턴도 가능

static void GetInfo(out string name, out int age)
{
    name = "철수";     // 반드시 대입
    age = 20;
}

GetInfo(out string n, out int a);   // 호출할 때도 out을 붙임
Console.WriteLine($"{n}, {a}");     // 철수, 20


static bool TryDivide(int a, int b, out int result)
{
    if (b == 0)
    {
        result = 0;        // 실패해도 대입해야 함! 빼먹으면 에러
        return false;
    }
    result = a / b;
    return true;
}

- 주로 이렇게 Try 사용
if (int.TryParse(input, out int n))
    Console.WriteLine(n);          // 성공 → n 사용
else
    Console.WriteLine("숫자 아님"); // 실패 → n은 0

dict.TryGetValue(key, out var v);
queue.TryDequeue(out var item);
stack.TryPop(out var top);

## vs ref
                ref	            out
호출 전 초기화	필요	        불필요
메서드 안 대입	선택	        필수
메서드 안 읽기	처음부터 가능	대입 후에만
용도	        기존 값 수정	결과 내보내기

## return
    매서드를 끝내고 값을 호출한 곳에 돌려주는 키워드
    가지고 온 타입에 맞춰 돌려줘야되며 void는 그냥 return 만 써도됨


// 이런거 하면 안됨
static void Buy(bool isOpen, int gold, int price)
{
    if (isOpen)
    {
        if (price > 0)
        {
            if (gold >= price)
            {
                Console.WriteLine("구매");
            }
        }
    }
}


// 이렇게사용
static void Buy(bool isOpen, int gold, int price)
{
    if (!isOpen) return;
    if (price <= 0) return;
    if (gold < price) return;

    Console.WriteLine("구매");
}
*/

// 재귀함수(Recursion)
//  자기 자신을 다시 호출하는 메서드
/*
반복문: 같은 코드 블록을 돌면서(loop) 반복해요. 상태는 변수(i, sum 등)에 저장해요.
재귀: 자기 자신을 호출해서 반복. 상태는 호출할 때마다 인자와 호출 스택에 저장돼요.

반복문:  0 → 1 → 3 → 6 → 10 → 15       (변수 sum이 계속 갱신됨)
재귀:    5 + (4 + (3 + (2 + (1 + 0))))   (호출이 쌓였다가 돌아오며 계산됨)

static void Countdown(int n)
{
    if (n == 0)                 // 종료 조건
    {
        Console.WriteLine("발사!");
        return;
    }
    Console.WriteLine(n);
    Countdown(n - 1);           // 자기 자신 호출 (더 작은 문제)
}

Countdown(3);   // 3, 2, 1, 발사! 
--------------------------------------------------
static int Factorial(int n)
{
    if (n <= 1) return 1;            // 종료 조건 없으면 예외남
    return n * Factorial(n - 1);     // 재귀 호출
}

Console.WriteLine(Factorial(5));     // 120
--------------------------------------------------
static int Fib(int n) => n <= 1 ? n : Fib(n - 1) + Fib(n - 2);   // 같은 값을 중복 계산 (매우 느림)

static long FibLoop(int n)                                       // 반복문이면 빠름
{
    long a = 0, b = 1;
    for (int i = 0; i < n; i++)
        (a, b) = (b, a + b);
    return a;
}
재귀는 구조가 단순해도 중복 계산이 생기면 급격히 느려져요.
그럴 땐 메모이제이션(Dictionary에 저장)이나 반복문으로 바꿔요.
*/

// 재귀 예제
/*
로켓 카운트 다운

int n = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
CountDown(n);

static void CountDown(int n)
{
    if(n == 0)
    {
        Console.WriteLine("발사!");
        return;
    }
    Console.WriteLine(n);
    CountDown(n-1);
}

n+(n-1).... 문제

int q = int.Parse(Console.ReadLine());
int[] numbers = new int[q];
for (int i = 0; i < q; i++)
    numbers[i] = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
for(int k = 0; k < q; k++)
{
    Console.WriteLine(sumCount(numbers[k]));
}

static int sumCount(int x)
{
    if(x == 0) return 0;
    return x + sumCount(x-1);
}

n! 문제

int q = int.Parse(Console.ReadLine());
int[] numbers = new int[q];
for (int i = 0; i < q; i++)
    numbers[i] = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
int Factorial(int n)
{
    if(n == 1) return 1;
    return n * Factorial(n-1);
}

for(int k = 0; k < q; k++)
{
    Console.WriteLine(Factorial(numbers[k]));
}
*/


// class
//  ㄴ 데이터(변수)와 기능(메서드)를 하나로 묶은 설계도
//  ㄴ 이걸 만들어서 객체(인스턴스)를 만들어서 씀
/*


Monster slime = new Monster();
slime.Name = "슬라임";
slime.Hp = 100;
slime.Attack = 1;

Monster orc = new Monster();
orc.Name = "오크";
orc.Hp = 1000;
orc.Attack = 10;

Console.WriteLine($"오크 체력 : {orc.Hp}");
Console.WriteLine($"슬라임 체력 : {slime.Hp}");
Console.WriteLine("TakeDamegeCount : " + Monster.TakeDamegeCount);

slime.TakeDamage(orc.Attack);

Console.WriteLine($"오크 체력 : {orc.Hp}");
Console.WriteLine($"슬라임 체력 : {slime.Hp}");
Console.WriteLine("TakeDamegeCount : " + Monster.TakeDamegeCount);

orc.TakeDamage(slime.Attack);

Console.WriteLine($"오크 체력 : {orc.Hp}");
Console.WriteLine($"슬라임 체력 : {slime.Hp}");
Console.WriteLine("TakeDamegeCount : " + Monster.TakeDamegeCount);

class Monster
{
    public string Name;
    public int Hp;
    public int Attack;

    public static int TakeDamegeCount = 0;

    public void TakeDamage(int damage)
    {
        Hp -= damage;

        if (Hp < 0)
        {
            Hp = 0;
        }
    }
}
*/


// 제너릭(Generic)
//  ㄴ 타입을 미리정하지 않고 사용할때 정하도록 만든 문법
/*
1. 개념

타입을 매개변수처럼 나중에 채우도록 만드는 문법이에요. 코드 로직은 하나만 쓰고, 사용할 때 int, string, Player 등 원하는 타입을 끼워 넣어요.

용어	        예	                의미
제네릭	        Box<T>, Max<T>()	이 문법 전체
타입 매개변수	T	                정의할 때의 빈칸
타입 인수	    int	                사용할 때 채운 실제 타입
닫힌 타입	    Box<int>	        타입 인수가 채워진 완성형
열린 타입	    Box<T>	            아직 빈칸이 있는 설계도 


$$ 예제
RewardBox.cs

class RewardBox<T>
{
    private T reward;

    public RewardBox(T reward)
    {
        this.reward = reward;
    }

    public void open()
    {
        Console.WriteLine($"상자를 열었다 : {reward}");
    }
}

program.cs

int gold = int.Parse(Console.ReadLine());
string item = Console.ReadLine();

// 여기에 코드를 작성하세요
RewardBox<int> goldBox = new RewardBox<int>(gold);
RewardBox<string> itemBox = new RewardBox<string>(item);

goldBox.open();
itemBox.open();
 
 
*/


// 델리게이트(Delegate)
//  ㄴ 메서드를 변수처럼 담아두고 나중에 호출할 수 있게 하는 타입
/*
null 체크 항상해야됨 
 
delegate int Calc(int a, int b);        // 선언: 반환 int, 매개변수 (int, int)인 메서드를 담을 수 있는 타입

static int Add(int a, int b) => a + b;
static int Mul(int a, int b) => a * b;

Calc c = Add;                           // 메서드를 변수에 담기 (괄호 없이 이름만)
Console.WriteLine(c(3, 4));             // 7

c = Mul;                                // 다른 메서드로 교체
Console.WriteLine(c(3, 4));             // 12

Action	반환값 없음 (void)	Action<string> p = s => Console.WriteLine(s);
Func<..., TResult>	반환값 있음 (마지막 타입이 반환)	Func<int,int,int> add = (a,b) => a+b;
Predicate<T>	bool 반환 (조건)	list.FindAll(x => x > 3) 에 쓰임

*/


// null 
//  ㄴ 아무 객체도 가르키지 않는 상태
/*
a?.B	    a 가 null 이면 B 를 꺼내지 않고 결과가 null	player?.Weapon

a ?? b	    a 가 null 이 아니면 a, null 이면 b	name ?? "이름 없음"

a ??= b	    a 가 null 일 때만 b 를 넣음	cache ??= new List<int>()
*/

// 람다식 =>
//  ㄴ 이름 없는 매서드를 한줄로 간단히 사용하는 법
/*
static int Square(int x)
{
    return x * x;
}

// 람다식 (같은 기능)
Func<int, int> square = x => x * x;


## 예제

int attack = int.Parse(Console.ReadLine());
int defense = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
DamageDel calc;

calc = (atk, def) => Math.Max(0, atk - def);
Console.WriteLine($"뺄셈 공식 : {calc(attack, defense)}");

calc = (atk, def) => atk * 100 / (100 + def);
Console.WriteLine($"비율 공식 : {calc(attack, defense)}");

calc = (atk, def) => 10;
Console.WriteLine($"고정 피해 : {calc(attack, defense)}");

delegate int DamageDel(int atk, int def);
*/


// event
//  ㄴ 바깥에서는 += 와 -= 로 등록만 하고 발생은 클래스 안에서만 가능한 델리게이트
/*
 어떤 일이 일어났다"는 사실을 다른 코드에 알려 주는 방식
    ㄴ 유튜브 구독이에요. 채널이 영상을 올리면, 구독자들이 알림을 받음
       채널은 구독자가 누구인지 몰라도 됨.

이벤트는 “일이 생기면 불러 달라” 를 등록받는 델리게이트이고, event 키워드를 붙여 만듭니다.

듣는 쪽은 +=, -= 로 메서드를 등록, 해제하고, 알리는 쪽은 일이 생긴 순간 ?.Invoke() 로 등록된 메서드를 순서대로 부릅니다.

알리는 쪽은 누가 듣는지 몰라서, 새 기능을 붙일 때 알리는 쪽 코드를 고치지 않습니다.

event 는 바깥에서 덮어쓰기, 비우기, 직접 일으키기를 막아(CS0070), 알리는 것을 그 일의 주인만 하게 합니다.

Action<int, int> 처럼 꺾쇠에 타입을 적어 무엇이 일어났는지 함께 넘깁니다.

등록한 쪽이 사라질 때 -= 로 해제하지 않으면 사라진 객체의 메서드가 불리고 객체가 치워지지 않습니다.


일이 생긴 것을 여러 곳에 알리고, 알리는 쪽이 듣는 쪽을 몰라야 함 (죽음, 레벨업, 체력 변화) => 이벤트 사용

결과를 돌려받아야 함 (계산 결과, 허락 여부)	=> 메서드나 Func 가 맞음

딱 한 곳이 반드시 처리해야 함 => 그냥 메서드 호출이 더 분명함


class Player
{
    public event Action<int> OnDamaged;      // 이벤트 선언

    private int hp = 100;

    public void TakeDamage(int dmg)
    {
        hp -= dmg;
        OnDamaged?.Invoke(dmg);              // 이벤트 발생 (구독자 전부 호출)
    }
}

Player p = new Player();

p.OnDamaged += dmg => Console.WriteLine($"UI: {dmg} 피해!");      // 구독
p.OnDamaged += dmg => Console.WriteLine("사운드: 아야!");          // 구독

p.TakeDamage(10);
// UI: 10 피해!
// 사운드: 아야!

바깥 코드가 할 수 있는 것	            public Action 필드	                public event Action
+=, -= 로 등록,  해제	                됨	                                됨
= 로 통째로 덮어쓰기	                됨 (남들이 등록한 것이 다 사라짐)	컴파일 에러
Died(monster), Invoke 로 직접 일으키기	됨 (안 죽었는데 죽었다고 알림)	    컴파일 에러
= null 로 비우기	                    됨	                                컴파일 에러


이벤트 기반 프로그래밍 (Event-Driven Programming)
    ㄴ 프로그램의 흐름을 코드 순서가 아니라 "사건(이벤트)이 발생하는 순서"가 결정하는 방식



*/

// event 예제
/*
플레이어가 공격을 맞을 때마다 지금 체력을 이벤트로 알리고, 체력바는 알림을 받을 때마다 체력바 : {체력}을 출력합니다. 체력바는 close번째 공격의 알림까지 받은 뒤 닫히므로, 그때 등록을 해제해 그 뒤로는 알림을 받지 않게 하세요.

클래스는 에디터의 파일 추가로 Player.cs처럼 클래스마다 파일을 따로 만들어 작성하세요.

만들 것

Player(체력): 이벤트 HpChanged와 체력 Hp를 가집니다. 알릴 때 지금 체력을 함께 넘깁니다.
void TakeDamage(int damage): 피해만큼 체력을 줄이고(0 아래로 내려가지 않음), HpChanged를 일으킵니다.
입력
첫째 줄에 체력, 둘째 줄에 공격 횟수 n, 이어서 피해량이 한 줄에 하나씩, 마지막 줄에 체력바를 닫는 공격 번호가 주어집니다.
시작 코드가 차례로 startHp, n, damages, close에 담아 둡니다. 공격 번호는 1부터 셉니다.
출력
체력바가 받은 알림마다 체력바 : {체력}을 한 줄씩 출력하고, 마지막 줄에 최종 체력 : {체력}을 출력합니다.
 
class Player
{
    public event Action<int> HpChanged;

    public int Hp {get; private set;}

    public Player(int hp)
    {
        Hp = hp;
    }

    public void TakeDamage(int damage)
    {
        Hp = Math.Max(0, Hp - damage);
        HpChanged?.Invoke(Hp);
    }
}


int startHp = int.Parse(Console.ReadLine());
int n = int.Parse(Console.ReadLine());
int[] damages = new int[n];
for (int i = 0; i < n; i++)
    damages[i] = int.Parse(Console.ReadLine());
int close = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
Player player = new Player(startHp);

int received = 0;

void HpBar(int hp)
{
    received++;
    Console.WriteLine($"체력바 : {hp}");
    if(received == close)
    {
        player.HpChanged -= HpBar;
    }
}

player.HpChanged += HpBar;

for(int i = 0; i < n; i++)
{
    player.TakeDamage(damages[i]);
}

Console.WriteLine($"최종 체력 : {player.Hp}");

###
몬스터가 공격을 차례로 받다가 체력이 0이 되는 순간, 이벤트로 한 번만 알리게 하세요. 알림을 받으면 몬스터 처치를 출력하고 점수를 100점 더합니다. 이미 쓰러진 몬스터는 다시 맞아도 알리지 않습니다.

클래스는 에디터의 파일 추가로 Monster.cs처럼 클래스마다 파일을 따로 만들어 작성하세요.

만들 것

Monster(체력): 이벤트 Died와 체력 Hp를 가집니다.
void TakeDamage(int damage): 피해만큼 체력을 줄이고(0 아래로 내려가지 않음), 이 공격으로 체력이 0이 되면 Died를 일으킵니다.
실행 코드에서 Died에 할 일 두 개를 등록합니다. 하나는 몬스터 처치를 출력하고, 하나는 점수를 100점 더합니다.
입력
첫째 줄에 체력, 둘째 줄에 공격 횟수 n, 이어서 피해량이 한 줄에 하나씩 주어집니다.
시작 코드가 차례로 startHp, n, damages에 담아 둡니다.
출력
알림을 받은 순간 몬스터 처치를 출력합니다.
공격을 모두 마친 뒤 남은 체력 : {체력}, 점수 : {점수}를 한 줄씩 출력합니다.


class Monster
{
    public event Action Died;

    public int Hp {get; private set;}

    public Monster(int hp)
    {
        Hp = hp;
    }

    public void TakeDamage(int damage)
    {
        if(Hp == 0) return;

        Hp = Math.Max(0, Hp - damage);

        if(Hp == 0)
        {
            Died?.Invoke();
        }
    }
}


int startHp = int.Parse(Console.ReadLine());
int n = int.Parse(Console.ReadLine());
int[] damages = new int[n];
for (int i = 0; i < n; i++)
    damages[i] = int.Parse(Console.ReadLine());

// 여기에 코드를 작성하세요
Monster monster = new Monster(startHp);
int score = 0;

monster.Died += () => Console.WriteLine("몬스터 처치");
monster.Died += () => score += 100;

for(int i = 0; i < n; i++)+
{
    monster.TakeDamage(damages[i]);
}

Console.WriteLine($"남은 체력 : {monster.Hp}");
Console.WriteLine($"점수 : {score}");
*/

// 예외 처리 - try catch
/*
string saved = "칠";

try
{
    int level = ParseLevel(saved);         // 예외가 날 수 있는 코드
    Console.WriteLine($"레벨 {level}");
}
catch (FormatException)                    // 이 종류의 예외가 오면 받음
{
    Console.WriteLine("저장 파일이 망가졌습니다");
}
Console.WriteLine("계속");
// 저장 파일이 망가졌습니다
// 계속


static int ParseLevel(string text)
{
    int level = int.Parse(text);
    return level;
}
 
*/

// static
//  ㄴ 객체(인스턴스)가 아니라 클래스 자체에 속하는 멤버를 만드는 키워드예요.
//     new로 객체를 만들지 않고 클래스 이름으로 바로 쓸 수 있어요.
//     Console.WriteLine, Math.Max, int.Parse가 전부 static 멤버예요.
/*
class Counter
{
    public int mine = 0;            // 인스턴스: 객체마다 따로
    public static int total = 0;    // static: 모든 객체가 하나를 공유

    public void Add()
    {
        mine++;
        total++;
    }
}

Counter a = new Counter();
Counter b = new Counter();
a.Add(); a.Add(); b.Add();

Console.WriteLine(a.mine);        // 2
Console.WriteLine(b.mine);        // 1
Console.WriteLine(Counter.total); // 3 (클래스 이름으로 접근)
 
*/

// exception 예제
/*
class Wallet
{
    public int gold;

    public Wallet(int gold)
    {
        this.gold = gold;
    }

    public void Pay(int price)
    {
        if(price <= 0)
        {
            throw new Exception("가격 오류");
        }

        if(price > gold)
        {
            throw new Exception("골드 부족");
        }

        gold -= price;
    }
}
 

int gold = int.Parse(Console.ReadLine());
int n = int.Parse(Console.ReadLine());
string[] inputs = new string[n];
for (int i = 0; i < n; i++)
    inputs[i] = Console.ReadLine();

// 여기에 코드를 작성하세요
Wallet wallet = new Wallet(gold);

foreach(string input in inputs)
{
    if(!int.TryParse(input, out int price))
    {
        Console.WriteLine($"숫자가 아님: {input}");
        continue;
    }

    try
    {
        wallet.Pay(price);
        Console.WriteLine($"구매 성공, 남은 골드 {wallet.gold}");
    }
    catch(Exception e)
    {
        Console.WriteLine($"구매 실패: {e.Message}");
    }
}
Console.WriteLine($"최종 골드 {wallet.gold}");
*/


// boxing VS unboxing
//  ㄴ 박싱과 언박싱은 값 형식(Value Type)과 참조 형식(Reference Type) 사이에서 데이터를 변환하는 과정
/*
박싱(Boxing): 값 형식의 데이터를 object 타입으로 변환하는 것

언박싱(Unboxing): object 타입에 저장된 데이터를 원래 값 형식으로 꺼내는 것 
 

구분      박싱              언박싱

의미      값 형식 → 객체   객체 → 값 형식

변환 방향 int → object     object → int

형 변환   암시적 변환 가능  명시적 변환 필요

메모리    일반적으로 객체   저장된 값 추출
          저장 공간 할당

성능      메모리 할당       변환 비용 발생
          비용 발생 
*/

// 유니티 설치!!
/*
유니티 쳐서 유니티 다운 유니티 ui까지 뜨면 오른쪽에 에디터 설치 필요한 버전 설치 6.7lts로 하긴함
*/