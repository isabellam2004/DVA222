using System.Runtime.InteropServices.Java;
using Cairo;
using Gtk;

namespace PRO1
{
    public class Gridget : DrawingArea  // Class that creates a widget that is a grid
    {
        int Rows;
        int Columns;
        int CellSize;
        Gdk.RGBA BackgroundColor;
        Gdk.RGBA GridColor;
        int Width;
        int Height;

        public Gridget(int rows, int columns, int cellsize, Gdk.RGBA backgroundcolor, Gdk.RGBA gridcolor)
        {
            this.Rows = rows;
            this.Columns = columns;
            this.CellSize = cellsize;
            this.BackgroundColor = backgroundcolor;
            this.GridColor = gridcolor;

            if(CellSize < 0)                                // input validation
                throw new Exception("Cellsize negative");
            if(Rows <0 || Columns < 0)
                throw new Exception("Amount of rows or columns are negative");
    
            this.Width = Columns*CellSize;
            this.Height = Rows*CellSize;
            SetSizeRequest(Width, Height);      // Requests widget size
        }
        protected override bool OnDrawn(Context cr) // Overrides OnDrawn with our own
        {
            DrawBackground(cr);
            DrawGrid(cr);
            
            return true;
        }
        private void DrawBackground(Context cr)   //Draws the background with specified background color
        {
            cr.SetSourceRGBA(BackgroundColor.Red, BackgroundColor.Green, BackgroundColor.Blue, BackgroundColor.Alpha);
            cr.Paint();

        }
        private void DrawGrid(Context cr)
        {
            // Setting the grid color
            cr.SetSourceRGBA(GridColor.Red, GridColor.Green, GridColor.Blue, GridColor.Alpha);
            
            // Sets the line thickness
            cr.LineWidth = 1;
            
            

            for(int i = 0; i <= Height; i = i + CellSize)       //Draws the horizontal lines
            {
                cr.MoveTo(0, i);
                cr.LineTo(Width, i); 
            }
            for(int j=0; j<=Width; j = j + CellSize)            // Draws the vertical lines
            {
                cr.MoveTo(j, 0);
                cr.LineTo(j, Height);    
            }

            cr.Stroke();
        }
    }











}