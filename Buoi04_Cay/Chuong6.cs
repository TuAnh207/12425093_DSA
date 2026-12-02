namespace Chuong6;



class Node

{

    public int info;

    public Node left;

    public Node right;

}



class Chuong6

{

    static void Main(string[] args)

    {

        string tenchuongtrinh;

        if (args.Length > 0)

            tenchuongtrinh = args[0];

        else

            tenchuongtrinh = Console.ReadLine();



        switch (tenchuongtrinh.ToLower())

        {

            case "1":

            case "bai1":

                Bai1();

                break;

            case "2":

            case "bai2":

                Bai2();

                break;

            case "3":

            case "bai3":

                Bai3();

                break;

            case "4":

            case "bai4":

                Bai4();

                break;

            case "5":

            case "bai5":

                Bai5();

                break;

            case "6":

            case "bai6":

                Bai6();

                break;

            case "7":

            case "bai7":

                Bai7();

                break;

            case "8":

            case "bai8":

                Bai8();

                break;

            default:

                Console.WriteLine("Không có bài này");

                break;

        }

    }



    static void Them(ref Node T, int x)

    {

        if (T == null)

        {

            T = new Node();

            T.info = x;

            T.left = null;

            T.right = null;

        }

        else if (x < T.info)

            Them(ref T.left, x);

        else if (x > T.info)

            Them(ref T.right, x);

    }



    static Node TaoCay()

    {

        Console.Write("Nhap so nut: ");

        int n = int.Parse(Console.ReadLine());

        Node T = null;

        for (int i = 0; i < n; i++)

        {

            Console.Write("Nut thu " + (i + 1) + ": ");

            int x = int.Parse(Console.ReadLine());

            Them(ref T, x);

        }

        return T;

    }



    static void NLR(Node T)

    {

        if (T != null)

        {

            Console.Write(T.info + " ");

            NLR(T.left);

            NLR(T.right);

        }

    }



    static void LNR(Node T)

    {

        if (T != null)

        {

            LNR(T.left);

            Console.Write(T.info + " ");

            LNR(T.right);

        }

    }



    static void LRN(Node T)

    {

        if (T != null)

        {

            LRN(T.left);

            LRN(T.right);

            Console.Write(T.info + " ");

        }

    }



    static int DemNut(Node T)

    {

        if (T == null)

            return 0;

        return 1 + DemNut(T.left) + DemNut(T.right);

    }



    static void Bai1()

    {

        Node T = TaoCay();

        Console.Write("Cay (NLR): ");

        NLR(T);

        Console.WriteLine();

        Console.WriteLine("So nut: " + DemNut(T));

    }



    static int TongNut(Node T)

    {

        if (T == null)

            return 0;

        return T.info + TongNut(T.left) + TongNut(T.right);

    }



    static void Bai2()

    {

        Node T = TaoCay();

        Console.Write("Cay (NLR): ");

        NLR(T);

        Console.WriteLine();

        Console.WriteLine("Tong cac nut: " + TongNut(T));

    }



    static void Bai3()

    {

        Node T = TaoCay();

        Console.Write("Cac nut: ");

        NLR(T);

        Console.WriteLine();

    }



    static void HienChan(Node T)

    {

        if (T != null)

        {

            if (T.info % 2 == 0)

                Console.Write(T.info + " ");

            HienChan(T.left);

            HienChan(T.right);

        }

    }



    static void Bai4()

    {

        Node T = TaoCay();

        Console.Write("Cay (NLR): ");

        NLR(T);

        Console.WriteLine();

        Console.Write("Cac nut chan: ");

        HienChan(T);

        Console.WriteLine();

    }



    static int DemChan(Node T)

    {

        if (T == null)

            return 0;

        if (T.info % 2 == 0)

            return 1 + DemChan(T.left) + DemChan(T.right);

        return DemChan(T.left) + DemChan(T.right);

    }



    static void Bai5()

    {

        Node T = TaoCay();

        Console.Write("Cay (NLR): ");

        NLR(T);

        Console.WriteLine();

        Console.WriteLine("So nut chan: " + DemChan(T));

    }



    static void Bai6()

    {

        Node T = TaoCay();

        Console.Write("Cay (NLR): ");

        NLR(T);

        Console.WriteLine();

        Console.Write("Nhap nut can dem con: ");

        int x = int.Parse(Console.ReadLine());



        Node p = T;

        while (p != null && p.info != x)

        {

            if (x < p.info)

                p = p.left;

            else

                p = p.right;

        }



        if (p == null)

            Console.WriteLine("Khong co nut " + x);

        else

        {

            int d = 0;

            if (p.left != null)

                d++;

            if (p.right != null)

                d++;

            Console.WriteLine("Nut " + x + " co " + d + " con");

            Console.WriteLine("Tong so con chau: " + (DemNut(p) - 1));

        }

    }



    static void Bai7()

    {

        Node T = TaoCay();

        Console.Write("Cay (NLR): ");

        NLR(T);

        Console.WriteLine();

        if (T == null || T.left == null)

            Console.WriteLine("Khong co cay con trai");

        else

        {

            Console.Write("Cay con trai: ");

            NLR(T.left);

            Console.WriteLine();

        }

    }



    static void Bai8()

    {

        Node T = TaoCay();

        Console.Write("NLR: ");

        NLR(T);

        Console.WriteLine();

        Console.Write("LNR: ");

        LNR(T);

        Console.WriteLine();

        Console.Write("LRN: ");

        LRN(T);

        Console.WriteLine();

    }

}