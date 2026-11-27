class Player
{
  public int hp;
  public int attack;

  public int Xcords;
  public int Ycords;
 

  //onstructor  
  public void player(int hp, int attack,int Xcords,int Ycords)
    {
      this.hp = hp;
      this.attack = attack;
      this.Xcords = Xcords;
      this.Ycords = Ycords;
    }
}
   /* 
  public int GETHP()
  {
    return hp;
  }
  public int GETATTACK()
  {
    return attack;
  }
  
}
class worldItem 
  {
    string name = "blank";
    char MapIcon ='.';
  }

  */
public class Program()
{
  public static void Main()
  {
    Console.WriteLine("forwards = w");
    Console.WriteLine("left = a");
    Console.WriteLine("right = d");
    Console.WriteLine("back = s");
    Player steve = new Player();
    Player enemy = new Player();
    enemy.player(12,2,1,1);
    steve.player(10,2,0,0);
    bool GameWin = false;
    

   int[,] grid = new int[8, 8];


  grid[steve.Xcords,steve.Ycords]= 1;

        // Call the subprogram
        DrawGrid(grid);
        while(GameWin == false)
        {
        Console.WriteLine("");
      string input = Console.ReadLine();
      if(input == "s")
    {
      grid[steve.Xcords,steve.Ycords]= 0;
      steve.Xcords = steve.Xcords + 1;
       grid[steve.Xcords,steve.Ycords]= 1;
    }
     else if(input == "w")
    {
      grid[steve.Xcords,steve.Ycords]= 0;
      steve.Xcords = steve.Xcords - 1;
       grid[steve.Xcords,steve.Ycords]= 1;
    }
    else if(input == "a")
    {
      grid[steve.Xcords,steve.Ycords]= 0;
      steve.Ycords = steve.Ycords - 1;
       grid[steve.Xcords,steve.Ycords]= 1;
    }
    else if(input == "d")
    {
      grid[steve.Xcords,steve.Ycords]= 0;
      steve.Ycords = steve.Ycords + 1;
       grid[steve.Xcords,steve.Ycords]= 1;
    }
    DrawGrid(grid);
        }
  }

   public static void DrawGrid(int[,] grid)
    {
        for (int row = 0; row < 8; row++)
        {
            for (int col = 0; col < 8; col++)
            {
                Console.Write(grid[row, col] + " ");
            }

            Console.WriteLine();
        }
    }
}