// ATT1//
// Console.WriteLine("Escreva o primiero número:");
// int num1 = int.Parse(Console.ReadLine());
// Console.WriteLine("Escreva o segundo número:");
// int num2 = int.Parse(Console.ReadLine());

// Console.WriteLine("A soma dos números é: " + (num1 + num2));
// Console.WriteLine("A subtração dos números é: " + (num1 - num2));
// Console.WriteLine("A multiplicação dos números é: " + (num1 * num2));
// Console.WriteLine("A divisão dos números é: " + (num1 / num2));

// ATT2//
//  Console.WriteLine("Escreva o um número:");
//  int num1 = int.Parse(Console.ReadLine());
//  Console.WriteLine(" O dobro do número é: " + (num1 * 2));
//  Console.WriteLine(" O triplo do número é: " + (num1 * 3));


// ATT3//
// Console.WriteLine("Escreva seu nome");
// string nome = Console.ReadLine();
// Console.WriteLine("Boas Vindas " + nome);

// ATT4//
// Console.WriteLine(" Digite sua idade");
// int idade = int.Parse(Console.ReadLine());
// Console.WriteLine(" Em 10 anos você terá: " + (idade + 10) + " anos");

// ATT5//
// Console.WriteLine(" Digite um número: ");
// int num1 = int.Parse(Console.ReadLine());

// if (num1 % 2 == 0)
// {
//     Console.WriteLine(" O número é par");
// }
// else
// {
//     Console.WriteLine(" O número é impar");
// }

// ATT6//
// Console.WriteLine(" Digite um número: ");
// int num1 = int.Parse(Console.ReadLine());
// Console.WriteLine(" Digite o segundo número: ");
// int num2 = int.Parse(Console.ReadLine());
// if (num1 > num2)
// {
//     Console.WriteLine(" O primeiro número é maior que o segundo");
// }
// else if (num1 < num2)
// {
//     Console.WriteLine(" O segundo número é maior que o primeiro");
// }
// else
// {
//     Console.WriteLine(" Os números são iguais");
// }

// ATT6//
// Console.WriteLine("Digite qual foi a sua nota de 0 a 10");
// int nota = int.Parse(Console.ReadLine());

// if (nota >= 0 && nota <= 10)
// {
//     if (nota >= 7)
//     {
//         Console.WriteLine("Aprovado");
//     }
//     if (nota == 6)
//     {
//         Console.WriteLine("Recuperação");
//     }
//     if (nota < 6)
//     {
//         Console.WriteLine("Reprovado");
//     }
// }

// ATT7//
// Console.WriteLine("Digite sua idade");
// int idade = int.Parse(Console.ReadLine());
// if (idade < 18)
// {
//     Console.WriteLine("Você é menor de idade");
// }
// else if (idade >= 18 && idade < 60)
// {
//     Console.WriteLine("Você é adulto");
// }
// else
// {
//     Console.WriteLine("Você é idoso");
// }

// ATT8//
// Console.WriteLine("Digite um número: ");
// int num1 = int.Parse(Console.ReadLine());
// if (num1 > 0)
// {
//     Console.WriteLine("O número é positivo ");
// }
// else if (num1 < 0)
// {
//     Console.WriteLine(" O número é negativo ");
// }
// else
// {
//     Console.WriteLine(" O número é zero ");
// }

// ATT9//
// for (int i = 1; i <= 10; i++)
// {
//     Console.WriteLine(i);
// }

// ATT10//
//  for (int i = 1; i <= 50; i++)
//         {
//             if (i % 2 == 0)
//             {
//                 Console.WriteLine(i);
//             }
//         }

// ATT11//
// Console.WriteLine("Digite um número: ");
// int num1 = int.Parse(Console.ReadLine());

// for (int i = 1; i<= 10; i++)
// {
//     Console.WriteLine($"{num1} x {i} = {num1 * i}");
// }

// ATT12//
// int num1;

// int soma = 0;

// do
// {
//     Console.WriteLine("Digite um numero (0 para parar):");
//     num1 = int.Parse(Console.ReadLine());

//     soma += num1;
// }

// while (num1 != 0);
// Console.WriteLine("A soma dos números é: " + soma);

// ATT13//
    {
        int positivos = 0;

        for (int i = 1; i <= 5; i++)
        {
            Console.Write($"Digite o {i}º número: ");
            int numero = int.Parse(Console.ReadLine());

            if (numero > 0)
            {
                positivos++;
            }
        }

        Console.WriteLine("Quantidade de números positivos: " + positivos);
    }
   