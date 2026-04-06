using System;
namespace PancakeSorting
{
    public class PancakeNode
    {
        public int Size { get; set; }          //Pankekin boyutu
        public PancakeNode Next { get; set; }  //Bir sonraki düğüm (alta doğru)
        public PancakeNode Prev { get; set; }  //Bir önceki düğüm (üste doğru)
        public PancakeNode(int size)
        {
            Size = size;
            Next = null;
            Prev = null;
        }
    }

    //Pankek yığınını (stack) temsil eden sınıf
    public class PancakeStack
    {
        public PancakeNode Head { get; private set; }  //Yığının tepesi (en üstteki pankek)
        private int count;
        public PancakeStack()
        {
            Head = null;
            count = 0;
        }

        //Yığının üstüne yeni pankek ekleme
        public void Push(int size)
        {
            PancakeNode newNode = new PancakeNode(size);
            if(Head != null)
            {
                newNode.Next = Head; 
                Head.Prev = newNode;  
            }
            Head = newNode; 
            count++;
        }

        //Üstten başlayarak ilk k pankeki ters çeviren FLIP işlemi
        public void Flip(int k)
        { 
            //Geçersiz flip durumları
            if(k <= 1 || k > count){
                Console.WriteLine($"Hata: Geçersiz k değeri ({k}). k 1 ile {count} arasında olmalıdır.");
                return; }

            PancakeNode current = Head;
            PancakeNode prevNode = null;
            PancakeNode nextNode = null;

            //k adet elemanı ters çevirmek için düğüm bağlantılarını güncelliyoruz
            for(int i = 0; i < k; i++)
            {
                nextNode = current.Next;
                current.Next = current.Prev;
                current.Prev = nextNode;
                prevNode = current;
                current = nextNode;
            }

            PancakeNode kPlusOneNode = current;  //k+1. düğüm
            PancakeNode newHead = prevNode;

            //Yeni baş (eski k. düğüm)
            newHead.Prev = null;

            //Eski baş (yeni k. düğüm) 
            PancakeNode oldHead = Head;
            oldHead.Next = kPlusOneNode;

            if(kPlusOneNode != null)
            {
                kPlusOneNode.Prev = oldHead;
            }
            Head = newHead;
        }

        public void PancakeSort()
        {
            for(int currSize = count; currSize > 1; currSize--)  //Yığının altından yukarı doğru sıralama yapar
            {
                int maxIndex = FindMaxIndex(currSize);

                //En büyük pankek en üstte değilse
                if(maxIndex != currSize - 1)
                {
                    if(maxIndex != 0)  //En büyüğü en üste getirir
                    { 
                        Flip(maxIndex + 1);
                        Console.Write("Flip(" + (maxIndex + 1) + "): ");
                        PrintStack();
                    }
    
                    //En büyüğü doğru yerine indirir
                    Flip(currSize);
                    Console.Write("Flip(" + currSize + "): ");
                    PrintStack();
                }
            }
        }

        //İlk n eleman içinde en büyük pankekin indeksini bulur
        private int FindMaxIndex(int n)
        {
            PancakeNode current = Head;
            int max = -1;
            int maxIndex = 0;

            for(int i = 0; i < n; i++)
            {
                if(current.Size > max)
                {
                    max = current.Size;
                    maxIndex = i;
                }
                current = current.Next;
            }
            return maxIndex;
        }

        public void PrintStack()
        {
            PancakeNode current = Head;
            while(current != null)
            {
                Console.Write(current.Size + " ");
                current = current.Next;
            }
            Console.WriteLine();
        }
    }

class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("PANKEK SIRALAMA (Pancake Sorting) ALGORİTMASI\n");
            PancakeStack stack = new PancakeStack();

            stack.Push(4);
            stack.Push(1);
            stack.Push(3);
            stack.Push(2);

            Console.WriteLine("Başlangıç Durumu (Üstten Alta):");
            stack.PrintStack();
            Console.WriteLine("\nSıralama Adımları:");
            stack.PancakeSort();
            Console.WriteLine("\nSonuç (Küçükten büyüğe):");
            stack.PrintStack();
        }
    }
}