decimal balance = 1500;
int b = 100;
int c = 50;
int d = 20;
int e = 10;
int f = 1;


int A = 786 / b;
int B = (786 % b) / c;
int C = (786 % b % c) / d;
int D = (786 % b % c % d) / e;
int E = 786 % b % c % d % e;
int F = A + B + C + D + E;

decimal commission = 786 * 0.01m;
balance -= 786;
balance -= commission;

Console.WriteLine($"Client: Ali ");
Console.WriteLine($"Take: 786 ");
Console.WriteLine($"100: {A}");
Console.WriteLine($"50: {B}");
Console.WriteLine($"20: {C}");
Console.WriteLine($"10: {D}");
Console.WriteLine($"1: {E}");
Console.WriteLine($"Notes: {F}");
Console.WriteLine($"Commission: {commission}");
Console.WriteLine($"Balance: {balance}");
Console.WriteLine(true);