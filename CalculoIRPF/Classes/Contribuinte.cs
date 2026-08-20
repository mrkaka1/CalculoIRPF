using System.Transactions;

public class Contribuinte
{
    public string _nome;
    public string _cpf;
    public double _salarioBruto;
    public int _numDependentes;
    public double _salarioLiquido;

    public void SetNome(string nome)
    {
        if(nome != "")
        {
            _nome = nome;
        }
    }

    public string GetNome()
    {
        return _nome;
    }

    public void SetCPF(string Cpf)
    {
        if (Cpf != "")
        {
            if (ValidaCPF(Cpf))
            {
                _cpf = Cpf;
            }
        }
    }

    public string GetCPF()
    {
        return _cpf;
    }

    public void SetSalarioBruto(double salarioBruto)
    {
        if (salarioBruto != 0 && salarioBruto != null && salarioBruto > 0)
        {
            _salarioBruto = salarioBruto;
        }
    }

    public double GetSalarioBruto()
    {
        return _salarioBruto;
    }

    public void SetNumDependentes(int numDependentes)
    {
        if (numDependentes != 0 && numDependentes != null && numDependentes > 0 )
        {
            _numDependentes = numDependentes;
        }
    }

    public int GetNumDependentes()
    {
        return _numDependentes;
    }

    public double GetSalarioLiquido()
    {
        return _salarioBruto - ContribINSS() - CalculoIRPF();
    }

    public bool ValidaCPF(string cpf)
    {
        int count = 10;
        double result = 0;
        double dig1 = 0;
        bool resul = false;
        cpf = cpf.Replace(".", "").Replace("-", "");
        if (cpf.Length == 11)
        {

            for (int i = 0; i < cpf.Length - 2; i++)
            {

                result += Convert.ToInt32(cpf[i].ToString()) * count;
                count--;
            }

            if (result % 11 >= 2)
            {
                dig1 = 11 - (result % 11);

                if (dig1 == Convert.ToInt32(cpf[9].ToString()))
                {
                    resul = true;
                    return resul;
                }
                else { return resul; }

            }
            else if (result % 11 < 2)
            {
                dig1 = 0;

                if (dig1 == Convert.ToInt32(cpf[9].ToString()))
                {
                    resul = true;
                    return resul;
                }
                else { return resul; }

            }
            else { Console.WriteLine("Digito não calculado!"); }

            result = 0;
            count = 11;

            for (int i = 0; i < cpf.Length - 1; i++)
            {

                result += Convert.ToInt32(cpf[i].ToString()) * count;
                count--;
            }
            Console.WriteLine($"Resultado {result}");

            if (result % 11 >= 2)
            {

                dig1 = 11 - (result % 11);

                if (dig1 == Convert.ToInt32(cpf[9].ToString()))
                {
                    resul = true;
                    return resul;
                }
                else { return resul; }

            }
            else if (result % 11 < 2)
            {

                dig1 = 0;

                if (dig1 == Convert.ToInt32(cpf[9].ToString()))
                {
                    resul = true;
                    return resul;
                }
                else { return resul; }

            }
            else { Console.WriteLine("Digito não calculado!"); }

        }
        else { Console.WriteLine("ERRADO"); }
        return false;
    }

    public double ContribINSS()
    {
        double faixa1 = 0;
        double faixa2 = 0;
        double faixa3 = 0;
        double faixa4 = 0;

        if (GetSalarioBruto() <= 1518)
        {
            faixa1 = GetSalarioBruto() * 0.075;
            return faixa1;
        }

        faixa1 = 1518 * 0.075;

        if (GetSalarioBruto() <= 2793.88)
        {
            faixa2 = (GetSalarioBruto() - 1518) * 0.09;
        }
        else
        {
            faixa2 = (2793.88 - 1518) * 0.09;
        }
        if (GetSalarioBruto() <= 4190.83)
        {
            faixa3 = (GetSalarioBruto() - 2793.88) * 0.12;
        }
        else
        {
            faixa3 = (4190.83 - 2793.88) * 0.12;
        }

        if (GetSalarioBruto() <= 8157.41)
        {
            faixa4 = (GetSalarioBruto() - 4190.83) * 0.14;
        }
        else
        {
            faixa4 = (8157.41 - 4190.83) * 0.14;
        }

        return faixa1 + faixa2 + faixa3 + faixa4;
    }

    public double BaseCalculo()
    {
        double valorDependente = GetNumDependentes() * 189.59;

        return GetSalarioBruto() - ContribINSS() - valorDependente;
    }

    public double CalculoIRPF()
    {
        double irpf = 0;
        if (BaseCalculo() > 0 && BaseCalculo() <= 2428.80)
        {
            return irpf;
        }
        else if (BaseCalculo() >= 2428.81 && BaseCalculo() <= 2826.65)
        {
            irpf = (BaseCalculo() * 0.075) - 182.16;
            return irpf;

        }
        else if (BaseCalculo() >= 2826.66 && BaseCalculo() <= 3751.05)
        {
            irpf = (BaseCalculo() * 0.15) - 394.16;
            return irpf;

        }
        else if (BaseCalculo() >= 3751.06 && BaseCalculo() <= 4664.68)
        {
            irpf = (BaseCalculo() * 0.225) - 675.49;
            return irpf;

        }
        else if (BaseCalculo() > 4664.68)
        {
            irpf = (BaseCalculo() * 0.275) - 908.73;
            return irpf;
        }
        return irpf;
    }


}