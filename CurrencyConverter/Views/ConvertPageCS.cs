using CommunityToolkit.Maui.Extensions;
using CommunityToolkit.Maui.Markup;
using CommunityToolkit.Maui.Views;
using Microsoft.Maui.Controls;
using Microsoft.Maui.Controls.Shapes;
using static CommunityToolkit.Maui.Markup.GridRowsColumns;

namespace CurrencyConverter.Views;

public class ConvertPageCS : BasePageCS //ContentPage
{
    enum Column { Flag, Code, Content, Separator, Button };

    public ConvertPageCS(ConvertViewModel viewModel)
    {
        BindingContext = viewModel;
        //Title = viewModel.Title;
        //this.Bind(TitleProperty, nameof(ConvertViewModel.Title));
        this.Bind(TitleProperty, getter: static (ConvertViewModel ViewModels) => ViewModels.Title);        
    }

    public override void Build()
    {
        // Android Surface Light and Dark
        this.SetAppThemeColor(BackgroundColorProperty, Color.FromArgb("#FAF9FD"), Color.FromArgb("#121316"));
        Content = new CollectionView()
        {
            SelectionMode = SelectionMode.Single,
            ItemsLayout = new LinearItemsLayout(ItemsLayoutOrientation.Vertical)
            {
                ItemSpacing = 7
            }
        }
        .Assign(out CollectionView ratesCollectionView)
        .Bind(SelectableItemsView.SelectedItemProperty, nameof(ConvertViewModel.SelectedCurrency))
        .Bind(ItemsView.ItemsSourceProperty, nameof(ConvertViewModel.Currencies))
        .ItemTemplate(new DataTemplate(() => new Border()
        {
            Style = new Style<Border>()
            .Add(VisualStateManager.VisualStateGroupsProperty, SelectedStateGroups),
            StrokeShape = new RoundRectangle() { CornerRadius = 8 },
            Content = new SwipeView()
            {
                RightItems =
                [
                    new SwipeItem()
                    {
                        IconImageSource = new FontImageSource()
                        {
                            Glyph = Helpers.MaterialIcons.Delete,
                            FontFamily = "MaterialIconsOutlined",
                            Size = 20.0,
                            Color = Colors.White
                        }
                    }
                    .Text("Delete")
                    .AppThemeBinding(SwipeItem.BackgroundColorProperty, Colors.Crimson, Colors.Crimson)
                    .BindCommand(static (ConvertViewModel vm) => vm.DeleteCurrencyCommand)
                ],
                Content = new Border()
                {
                    StrokeShape = new RoundRectangle() { CornerRadius = 8 },
                    Content = new Grid()
                    {
                        HeightRequest = 66,
                        ColumnDefinitions = Columns.Define(
                        (Column.Flag, 46),
                        (Column.Code, 40),
                        (Column.Content, Star),
                        (Column.Separator, 3),
                        (Column.Button, 40)),

                        Children =
                        {
                            new Border()
                            {
                                StrokeShape = new RoundRectangle() { CornerRadius = 12 },
                                Content = new Image().Bind(Image.SourceProperty, nameof(Currency.Image))
                            }
                            .Start()
                            .Margin(new Thickness(16,0,0,4))
                            .Height(24)
                            .Width(24)
                            .Column(Column.Flag),

                            new Label()
                            .Bind(Label.TextProperty, nameof(Currency.Code))
                            .CenterVertical()
                            .Margin(new Thickness(8,0,0,4))
                            .FontSize(14)
                            .Column(Column.Code),

                            new VerticalStackLayout()
                            {
                                Spacing = 3,
                                Children =
                                {
                                    new Label()
                                    .Text("€ 12.40 ")
                                    .End()
                                    .FontSize(16)
                                    .Bold(),

                                    new Label()
                                    .Text("1 USD = 0.9304 EUR")
                                    .End()
                                    .AppThemeColorBinding(Label.TextColorProperty, Colors.SlateGray, Colors.SlateGray)
                                    .FontSize(14)
                                }
                            }
                            .Padding(8,0)
                            .CenterVertical()
                            .Column(Column.Content),

                            new BoxView()
                            {
                                Color = Colors.Gainsboro,
                            }
                            .Width(1)
                            .Column(Column.Separator),

                            new ImageButton()
                            {
                                Source = "more_vert"
                            }
                            .Center()
                            .Column(Column.Button),
                        }
                    }
                }
            }
        }
        .AppThemeColorBinding(BackgroundColorProperty, Colors.White, Colors.White)
        .AppThemeColorBinding(Border.StrokeProperty, Colors.Gainsboro, Colors.Gainsboro)
        .Margin(16, 0)
        ));

        #region Header
        ratesCollectionView.Header = new HorizontalStackLayout()
        {
            Children =
            {
                new Label()
                .Bind(Label.TextProperty,
                //getter: static (ConvertViewModel vm)  => vm.SelectedCurrency.Code,
                getter: static (ConvertViewModel vm)  =>
                {
                    if (vm.SelectedCurrency is null)
                        return null;

                    return vm.SelectedCurrency.Code;
                },
                handlers:
                [
                    (vm => vm, nameof(ConvertViewModel.SelectedCurrency)),
                    (vm => vm.SelectedCurrency, nameof(ConvertViewModel.SelectedCurrency.Code)),
                ])
                .CenterVertical(),
            }
        }
        .Margin(20, 0)
        .Height(40);
        #endregion

        #region Footer
        ratesCollectionView.Footer = new Grid()
        {
            ColumnDefinitions = Columns.Define(Star, Star),
            Children =
            {
                new Button()
                {
                    ContentLayout = new Button.ButtonContentLayout(Button.ButtonContentLayout.ImagePosition.Left , 8),
                    ImageSource = new FontImageSource()
                    {
                        Glyph = Helpers.MaterialIcons.Add,
                        FontFamily = "MaterialIconsOutlined",
                        Size = 20.0,
                        Color = Colors.RoyalBlue,
                        FontAutoScalingEnabled = false,
                    }
                }
                .Bind(Button.CommandProperty,
                    getter: static (ConvertViewModel vm) => vm.GoToCurrenciesCommand)
                .Padding(18, 0)
                .Text("Add currency")
                .AppThemeBinding(Button.TextColorProperty, Colors.RoyalBlue, Colors.RoyalBlue)
                .Font(bold: true)
                .AppThemeBinding(Button.BackgroundColorProperty, Colors.AliceBlue, Colors.AliceBlue)
                .Start()
                .Column(0),

                new HorizontalStackLayout()
                {
                    Spacing = 4,
                    Children =
                    {
                        new Label()
                        .Text("Mid-market rates")
                        .AppThemeColorBinding(Label.TextColorProperty, Colors.SlateGray, Colors.SlateGray)
                        .CenterVertical(),

                        new Label()
                        .Text(Helpers.MaterialIcons.Info)//("\ue88e")
                        .Font("MaterialIconsOutlined", 20)
                        .AppThemeColorBinding(Label.TextColorProperty, Colors.SlateGray, Colors.SlateGray)
                        .CenterVertical(),
                    }
                }
                .TapGesture(onTapped: () =>
                {
                    var popup = new MidMarketPopup();
                    this.ShowPopup(popup);
                })
                .End()
                .Column(1),
            }
        }
       .Paddings(16, 0, 16, 30); 
        #endregion
    }

    
    private VisualStateGroupList SelectedStateGroups { get; } =
    [
        new VisualStateGroup()
        {
            Name = nameof(VisualStateManager.CommonStates),
            States =
            {
                new VisualState()
                {
                    Name = VisualStateManager.CommonStates.Normal,
                },
                new VisualState()
                {
                    Name = VisualStateManager.CommonStates.Selected,
                    Setters =
                    {
                        new Setter()
                        {
                            Property = Border.StrokeProperty,
                            Value = Colors.RoyalBlue,
                        },
                        new Setter()
                        {
                            Property = Border.StrokeThicknessProperty,
                            Value = 2,
                        },
                        new Setter()
                        {
                            Property = CollectionView.BackgroundColorProperty,
                            Value = Colors.White,
                        },
                    }
                }
            }
        }
    ];

}