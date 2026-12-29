namespace PRO1
{
    using Gtk;
    public class Client // Class that uses custom widget Gridget
    {
        
        public Client()
        {
            // Sets all variables to whatever
            int rows = 2;
            int columns = 3;
            int cellsize = 150;
            
            Gdk.RGBA backgroundColor = new Gdk.RGBA();
            backgroundColor.Parse("grey");                  // Set background color
            
            Gdk.RGBA gridColor = new Gdk.RGBA();
            gridColor.Parse("black");                       // Set grid color
            
            
            Window window = new Window("Grid"); // Creates a window
            // window.SetDefaultSize(800, 600);
            window.DeleteEvent += (sender, args) => Application.Quit();

            // Create a gridget
            Gridget grid = new Gridget(rows, columns, cellsize, backgroundColor, gridColor);

            // Adds the gridget to the window
            window.Add(grid);
            
            window.ShowAll();
        }
        
    }




}