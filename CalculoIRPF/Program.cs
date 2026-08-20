Contribuinte ct = new Contribuinte();

Console.WriteLine("------ CALCULO DE IRPF -------\n\n");
Console.Write("Informe seu nome: ");
ct.SetNome(Console.ReadLine());

Console.Write("Informe seu CPF: ");
ct.SetCPF(Console.ReadLine());

Console.Write("Informe seu salario: ");
ct.SetSalarioBruto(Convert.ToDouble(Console.ReadLine()));

Console.Write("Informe seus Dependentes: ");
ct.SetNumDependentes(Convert.ToInt32(Console.ReadLine()));

Console.WriteLine("\nINSS");
Console.WriteLine(ct.ContribINSS().ToString("C2"));
Console.WriteLine("\nBase Calculo");
Console.WriteLine(ct.BaseCalculo().ToString("C2"));
Console.WriteLine("\nIRPF");
Console.WriteLine(ct.CalculoIRPF().ToString("C2"));
Console.WriteLine("\nSalario Liquido");
Console.WriteLine(ct.GetSalarioLiquido().ToString("C2"));

Console.WriteLine($"Olá {ct.GetNome()}, seu sálario líquido é de {ct.GetSalarioLiquido().ToString("C2")}");
