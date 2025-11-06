
int[] odds = new int[500];
int j = 0;

for (int i = 1; i < 1000; i += 2)
{
    odds[j] = i;
    j++;
}

foreach (int odd in odds)
{
    Console.WriteLine(odd);
}