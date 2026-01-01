namespace calculadora
{
    public class Program
    {
        public static void Main()
        {
            Console.WriteLine("Calculadora bem simples");

            Console.WriteLine("digite o numero 1º");
            int number1 = Convert.ToInt32(Console.ReadLine());

            Console.WriteLine("Digite o numero 2º");
            int number2 = Convert.ToInt32(Console.ReadLine());

            int sum = number1 + number2;
            Console.WriteLine("O valor da Suma é" + " "+ sum);
            int subtraction = number1 - number2;
            Console.WriteLine("O valor da Subtração é" + " "+ subtraction);
            int multiplication = number1 * number2;
            Console.WriteLine("O valor da Multiplicação é" +" "+ multiplication);
            int division = number1 / number2;
            Console.WriteLine("O valor da Divisão é" + " "+division);
            int module = number1 % number2;
            Console.WriteLine("O resto da Divisão é" + " " +module);

            Console.WriteLine("== FIM DOS CACULOS ==");

        }
    }
}