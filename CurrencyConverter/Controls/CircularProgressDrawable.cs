using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Controls
{
    class CircularProgressDrawable : IDrawable
    {
        public Color StrokeColor { get; set; }
        public Color BackgroundColor { get; set; }
        public Color ProgressColor { get; set; }
        public Color TextColor { get; set; }
        public double Progress {  get; set; }
        

        public void Draw(ICanvas canvas, RectF dirtyRect)
        {
            
            throw new NotImplementedException();
        }
    }
}
