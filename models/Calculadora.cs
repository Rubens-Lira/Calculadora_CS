using System;

namespace calculadora;

public static class Calculadora
{
  public static int Somar(int a, int b) => a + b;
  public static int Subtrair(int a, int b) => a - b;
  public static int Multiplicar(int a, int b) => a * b;
  public static double Dividir(int a, int b)
  {
    if (b == 0) throw new DivideByZeroException("Divisão por zero não é permitida.");
    return (double)a / b;
  }
  public static int Fatorial(int a, int res = 1)
  {
    if (a == 1) return res;
    return Fatorial(a - 1, res * a);
  }
  public static bool EPrimo(int a, int num = 2)
  {
    if (a <= 1) return false;
    if (a == 2) return true;
    if (a % num == 0) return false;
    if (num * num > a) return true;
    return EPrimo(a, num + 1);
  }
}