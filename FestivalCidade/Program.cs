using static System.Runtime.InteropServices.JavaScript.JSType;

import java.util.Scanner;

public class FestivalCidade
{
    public static void main(String[] args)
    {

        Scanner scanner = new Scanner(System.in);

        System.out.print("Nome do fã: ");
        String nomeFa = scanner.nextLine();

        scanner.close();

        System.out.print("Quantidade de dias de show: ");
        int quantidadeDias = scanner.nextInt();
        scanner.nextLine();

        System.out.print("Cupom de desconto: ");
        String cupom = scanner.nextLine();

        double taxaServico = 15.00;
        double precoPorDia = 120.00;

        double custoBruto =
                taxaServico + (quantidadeDias * precoPorDia);

        double desconto = 0.00;

        if (cupom.equalsIgnoreCase("ROCK10"))
        {
            desconto = custoBruto * 0.10;
        }

        double valorFinal = custoBruto - desconto;

        System.out.print("Pontuação do clube de fidelidade: ");
        int pontuacaoFidelidade = scanner.nextInt();

        boolean acessoLoungeVip =
        quantidadeDias > 2 && pontuacaoFidelidade >= 500;

        System.out.println("\nCheckout: ");
        System.out.println("Fã: " + nomeFa.toUpperCase());
        System.out.printf("Valor bruto: R$ %.2f%n", custoBruto);
        System.out.printf("Valor final: R$ %.2f%n", valorFinal);
        System.out.println(
                "Acesso ao Lounge VIP: " + acessoLoungeVip
        );
    }
}