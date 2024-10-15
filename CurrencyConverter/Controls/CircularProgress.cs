using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CurrencyConverter.Controls
{
    public class CircularProgress : GraphicsView
    {
        CircularProgressDrawable CircularProgressDrawable { get; set; } = new();
        public CircularProgress()
        {
            Drawable = CircularProgressDrawable;
        }

        public static readonly BindableProperty StrokeColorProperty = 
            BindableProperty.Create(nameof(StrokeColor), typeof(Color), typeof(CircularProgress), default(Colors),
             propertyChanged: (bindableObject, oldValue, newValue) =>
             {
                 if (newValue != null && bindableObject is CircularProgress circularCountdown)
                 {
                     //circularCountdown.UpdateStrokeColor();
                 }
             });

        public static new readonly BindableProperty BackgroundColorProperty =
            BindableProperty.Create(nameof(BackgroundColor), typeof(Color), typeof(CircularProgress), default(Colors),
             propertyChanged: (bindableObject, oldValue, newValue) =>
             {
                 if (newValue != null && bindableObject is CircularProgress circularCountdown)
                 {
                     //circularCountdown.UpdateStrokeColor();
                 }
             });

        public static readonly BindableProperty ProgressColorProperty =
            BindableProperty.Create(nameof(ProgressColor), typeof(Color), typeof(CircularProgress), default(Colors),
             propertyChanged: (bindableObject, oldValue, newValue) =>
             {
                 if (newValue != null && bindableObject is CircularProgress circularCountdown)
                 {
                     //circularCountdown.UpdateStrokeColor();
                 }
             });

        public static readonly BindableProperty TextColorProperty = 
            BindableProperty.Create(nameof(TextColor), typeof(Color), typeof(CircularProgress), default(Colors),
            propertyChanged: (bindableObject, oldValue, newValue) =>
            {
                if (newValue != null && bindableObject is CircularProgress circularCountdown)
                {
                    //circularCountdown.UpdateStrokeColor();
                }
            });

        public static readonly BindableProperty FontSizeProperty =
            BindableProperty.Create(nameof(FontSize), typeof(double), typeof(CircularProgress), 24.0d, BindingMode.TwoWay,
                propertyChanged: OnFontSizeChanged);


        public Color StrokeColor
        {
            get => (Color)GetValue(StrokeColorProperty);
            set => SetValue(StrokeColorProperty, value);
        }

        public new Color BackgroundColor
        {
            get => (Color)GetValue(BackgroundColorProperty);
            set => SetValue(BackgroundColorProperty, value);
        }

        public Color ProgressColor
        {
            get => (Color)GetValue(ProgressColorProperty);
            set => SetValue(ProgressColorProperty, value);
        }

        public Color TextColor
        {
            get => (Color)GetValue(TextColorProperty);
            set => SetValue(TextColorProperty, value);
        }

        public double FontSize
        {
            get => (double)GetValue(FontSizeProperty);
            set => SetValue(FontSizeProperty, value);
        }

        static void OnFontSizeChanged(BindableObject bindable, object oldValue, object newValue)
        {

        }
    }
}
