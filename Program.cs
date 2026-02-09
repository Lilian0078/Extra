// See https://aka.ms/new-console-template for more information
public class Banco
{
    public string Nome { get; set; }

    private string _codigoBacen;
    public string CodigoBACEN
    {
        get { return _codigoBacen; }
        set
        {
            if (value.Length == 3)
            {
                _codigoBacen = value;
            }
            else
            {
                Console.WriteLine("ERRO: Código BACEN deve ter 3 dígitos!");
            }
        }
    }

    public class Transacao
    {
        private double valor;

        public double Valor
        {
            get { return valor; }
            set
            {
                if (value > 0)
                {
                    valor = value;
                }
                else
                {
                    Console.WriteLine("Valor da transação deve ser positivo");
                }
            }
        }
    }

    class Program
    {
        static void Main(string[] args)
        {
            Transacao transacao1 = new Transacao();

            transacao1.Valor = 100;  //teste com o valor válido
            Console.WriteLine("Valor da transação: " + transacao1.Valor);
            transacao1.Valor = -50;  //teste com o valor inválidoido

        }
    }


}
