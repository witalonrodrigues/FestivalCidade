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
    }
}