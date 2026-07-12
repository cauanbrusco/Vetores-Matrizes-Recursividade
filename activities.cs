public static class activities 
{
    
public static void Questao1()
{
    string[] nomeAlunos = new string[5];
Console.WriteLine ("informe o nome dos alunos:"); 
for (int i = 0; i < nomeAlunos.Length; i++)
{
    Console.WriteLine($"Aluno {i + 1}:");
    nomeAlunos[i] = Console.ReadLine();
}
}        
public static void Questao2()
{
    double[] numeros = new double[5];
    double soma = 0;

    Console.WriteLine("informe nota dos alunos:");
    for (int i = 0; i < numeros.Length; i++)
    {
        Console.Write($"Aluno {i + 1}: ");
        numeros[i] = double.Parse(Console.ReadLine());
        soma += numeros[i];
    }

    double media = soma / numeros.Length;
    Console.WriteLine($"Média dos alunos: {media:F2}");
}

public static void Questao3()
{

}
public static void Questao4()
{
    
}
public static void Questao5()
{
    
}
public static void Questao6()
{
  
} 
public static void Questao7()
{

}
public static void Questao8()
{
    
}
public static void Questao9()
{
   
}
public static void Questao10()
{
    
}
}