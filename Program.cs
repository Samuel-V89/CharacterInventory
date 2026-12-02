namespace CharacterInventory;
/*
    CONSIGNES
    Créer trois tableaux : 
        1. itemNames
        2. itemQuantities
        3. itemValues
    
    Donner une valeur pour 4 élements dans chacun de ses tableaux
    S'assurer que les valeurs soient ordonnées pour en faire des tableaux parallèles
    Afficher tout l'inventaire
    Calculer le nombre total d'éléments dans l'inventaire
    Calculer la valeur totale de l'inventaire en pièces d'or (basé sur le 3e tableau)
    Afficher le nom de l'élément le plus cher de l'inventaire
 */
class Program
{
    static void Main(string[] args)
    {
        string[] itemNames = { "Sword", "Axe", "Bow", "Crossbow", "Excalibur" };
        int[] itemQuantities = { 5, 3, 8, 3, 1 };
        int[] itemPrices = { 20, 35, 15, 40, 100 };

        int mostExpensiveItem = 0; //index de l'élément par défaut
        int totalQuantities = 0;
        int totalValue = 0;

        for (int i = 0; i < itemNames.Length; i++)
        {
            Console.WriteLine( "Inventory : " + itemNames[i] + " ,Quantity : " + itemQuantities[i] + " ,Price : " + itemPrices[i]);
            
            totalQuantities += itemQuantities[i];
            totalValue += (itemPrices[i] * itemQuantities[i]);

            if (itemPrices[i] > itemPrices[mostExpensiveItem])
            {
                mostExpensiveItem = i;
            }
        }
        
        Console.WriteLine("\nTotal item : " + totalQuantities  + " item");
        Console.WriteLine("\nTotal value : " + totalValue.ToString() + " gold");
        Console.WriteLine("Most expensive item : " + mostExpensiveItem.ToString());
    }
}