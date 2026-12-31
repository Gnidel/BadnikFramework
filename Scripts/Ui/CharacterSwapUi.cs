using System;
using System.Collections.Generic;
using Godot;

public partial class CharacterSwapUi : ColorRect
{
    [Export]
    public float SelectedBannerWidth = 330;

    [Export]
    public float SelectedBannerHeight = 120;

    [Export]
    public float UnselectedBannerWidth = 260;

    [Export]
    public float UnselectedBannerHeight = 78;

    [Export]
    public float TransitionDuration = 0.22f;

    [Export]
    public OnePlayerUI OnePlayerUI;

    private readonly List<CharacterBanner> banners = new();
    private VBoxContainer bannerContainer;
    private VBoxContainer rosterContainer;
    private ButtonPromptTextLabel previousPromptHandler;
    private ButtonPromptTextLabel nextPromptHandler;

    private sealed class CharacterBanner
    {
        public PlayerController Player;
        public HBoxContainer Row;
        public Control Banner;
        public TextureRect Artwork;
        public Control PlayerIdentifierBadge;
        public Label PlayerIdentifierLabel;
        public bool IsSelected;
        public bool IsPlayerCharacter;
        public Tween Transition;
    }

    public override void _Ready()
    {
        Color = Colors.Transparent;
        var previousLayout = GetNodeOrNull<Control>("MarginContainer");
        if (previousLayout != null)
        {
            RemoveChild(previousLayout);
            previousLayout.QueueFree();
        }

        bannerContainer = new VBoxContainer
        {
            AnchorRight = 1,
            AnchorBottom = 1,
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        bannerContainer.AddThemeConstantOverride("separation", 4);
        AddChild(bannerContainer);

        previousPromptHandler = CreatePromptHandler(
            "[input]actioncharaswap_l[/input]"
        );
        bannerContainer.AddChild(previousPromptHandler.RichTextLabel);

        rosterContainer = new VBoxContainer
        {
            Alignment = BoxContainer.AlignmentMode.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        rosterContainer.AddThemeConstantOverride("separation", 8);
        bannerContainer.AddChild(rosterContainer);

        nextPromptHandler = CreatePromptHandler(
            "[input]actioncharaswap_r[/input]"
        );
        bannerContainer.AddChild(nextPromptHandler.RichTextLabel);
    }

    public override void _Process(double delta)
    {
        if (
            PlayersManager.Instance == null
            || !PlayersManager.Instance.CharacterSwappingEnabled
            || PlayerController.Instances.Count < 2
            || OnePlayerUI == null
        )
        {
            Visible = false;
            return;
        }

        Visible = true;
        if (RosterChanged())
        {
            RebuildBanners();
        }

        if (OnePlayerUI.PlayerID < 0 || OnePlayerUI.PlayerID >= PlayerController.Instances.Count)
        {
            return;
        }

        var selectedPlayer = PlayerController.Instances[OnePlayerUI.PlayerID];
        if (OnePlayerUI.LastInputType != PlayerInput.InputType.NONE)
        {
            selectedPlayer.PlayerInput.LastInputType = OnePlayerUI.LastInputType;
        }

        BindPromptToPlayer(previousPromptHandler, selectedPlayer);
        previousPromptHandler.HandleInputTag();
        BindPromptToPlayer(nextPromptHandler, selectedPlayer);
        nextPromptHandler.HandleInputTag();

        for (var i = 0; i < banners.Count; i++)
        {
            var banner = banners[i];
            var selected = banner.Player == selectedPlayer;
            var isPlayerCharacter = IsPlayerCharacter(banner.Player);
            if (selected != banner.IsSelected || isPlayerCharacter != banner.IsPlayerCharacter)
            {
                AnimateBanner(banner, selected, isPlayerCharacter);
                banner.IsSelected = selected;
                banner.IsPlayerCharacter = isPlayerCharacter;
            }

            var playerIdentifier = GetPlayerIdentifier(banner.Player);
            banner.PlayerIdentifierBadge.Visible = playerIdentifier.Length > 0;
            banner.PlayerIdentifierLabel.Text = playerIdentifier;
        }

        var requiredHeight = 0f;
        requiredHeight += 2 * 32 + 2 * 4 + (banners.Count - 1) * 8;
        foreach (var banner in banners)
        {
            var height =
                banner.IsSelected || banner.IsPlayerCharacter
                    ? SelectedBannerHeight
                    : UnselectedBannerHeight;
            requiredHeight += height + 10;
        }
        OffsetTop = -requiredHeight / 2;
        OffsetBottom = requiredHeight / 2;
    }

    private bool RosterChanged()
    {
        if (banners.Count != PlayerController.Instances.Count)
        {
            return true;
        }

        for (var i = 0; i < banners.Count; i++)
        {
            if (banners[i].Player != PlayerController.Instances[i])
            {
                return true;
            }
        }

        return false;
    }

    private void RebuildBanners()
    {
        foreach (var banner in banners)
        {
            banner.Row.QueueFree();
        }
        banners.Clear();

        for (var i = 0; i < PlayerController.Instances.Count; i++)
        {
            var player = PlayerController.Instances[i];
            var banner = CreateBanner(player);
            banners.Add(banner);
            rosterContainer.AddChild(banner.Row);
        }
    }

    private CharacterBanner CreateBanner(PlayerController player)
    {
        var row = new HBoxContainer
        {
            CustomMinimumSize = new Vector2(350, UnselectedBannerHeight + 10),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            Alignment = BoxContainer.AlignmentMode.End,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        var banner = new Control
        {
            CustomMinimumSize = new Vector2(UnselectedBannerWidth, UnselectedBannerHeight),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        row.AddChild(banner);

        var background = new ColorRect
        {
            AnchorRight = 1,
            AnchorBottom = 1,
            Color = new Color(0, 0, 0, 0.5f),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        banner.AddChild(background);

        var artwork = new TextureRect
        {
            AnchorRight = 1,
            AnchorBottom = 1,
            ExpandMode = TextureRect.ExpandModeEnum.IgnoreSize,
            StretchMode = TextureRect.StretchModeEnum.KeepAspectCovered,
            Modulate = new Color(1, 1, 1, 0.5f),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        if (player.CharacterSwapIcon != null)
        {
            artwork.Texture = player.CharacterSwapIcon;
        }
        else
        {
            GD.PushWarning(
                $"No character swap icon assigned in the prefab for '{player.CharacterName}'."
            );
        }
        banner.AddChild(artwork);

        var playerIdentifierBadge = new Control
        {
            Position = new Vector2(8, 8),
            Size = new Vector2(54, 32),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        var playerIdentifierBackground = new ColorRect
        {
            AnchorRight = 1,
            AnchorBottom = 1,
            Color = new Color(0, 0, 0, 0.8f),
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        playerIdentifierBadge.AddChild(playerIdentifierBackground);

        var playerIdentifierLabel = new Label
        {
            AnchorRight = 1,
            AnchorBottom = 1,
            HorizontalAlignment = HorizontalAlignment.Center,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        playerIdentifierLabel.AddThemeFontSizeOverride("font_size", 22);
        playerIdentifierLabel.AddThemeColorOverride("font_color", Colors.White);
        playerIdentifierLabel.AddThemeColorOverride("font_outline_color", Colors.Black);
        playerIdentifierLabel.AddThemeConstantOverride("outline_size", 4);
        playerIdentifierBadge.AddChild(playerIdentifierLabel);
        banner.AddChild(playerIdentifierBadge);

        var nameLabel = new Label
        {
            Text = player.CharacterName,
            AnchorTop = 1,
            AnchorRight = 1,
            AnchorBottom = 1,
            OffsetLeft = 10,
            OffsetTop = -34,
            OffsetRight = -10,
            OffsetBottom = -5,
            HorizontalAlignment = HorizontalAlignment.Left,
            VerticalAlignment = VerticalAlignment.Center,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        banner.AddChild(nameLabel);

        return new CharacterBanner
        {
            Player = player,
            Row = row,
            Banner = banner,
            Artwork = artwork,
            PlayerIdentifierBadge = playerIdentifierBadge,
            PlayerIdentifierLabel = playerIdentifierLabel,
        };
    }

    private ButtonPromptTextLabel CreatePromptHandler(string text)
    {
        var promptLabel = new RichTextLabel
        {
            CustomMinimumSize = new Vector2(350, 32),
            SizeFlagsHorizontal = Control.SizeFlags.ExpandFill,
            BbcodeEnabled = true,
            FitContent = false,
            ScrollActive = false,
            HorizontalAlignment = HorizontalAlignment.Right,
            MouseFilter = Control.MouseFilterEnum.Ignore,
        };
        var promptHandler = new ButtonPromptTextLabel
        {
            Text = text,
            RichTextLabel = promptLabel,
            ControllerButtonToImageMapping = new Godot.Collections.Dictionary<string, string>
            {
                ["touch_actioncharaswap_l"] =
                    "res://SonicAssets/Images/Mobile/TouchButton_Charaswap_L.png",
                ["touch_actioncharaswap_r"] =
                    "res://SonicAssets/Images/Mobile/TouchButton_Charaswap_R.png",
            },
        };
        promptLabel.AddChild(promptHandler);
        return promptHandler;
    }

    private void BindPromptToPlayer(
        ButtonPromptTextLabel promptHandler,
        PlayerController player
    )
    {
        if (promptHandler.Player == player)
        {
            return;
        }

        if (promptHandler.Player?.PlayerInput != null)
        {
            promptHandler.Player.PlayerInput.OnInputTypeChange -=
                promptHandler.HandleInputTag;
        }

        promptHandler.Player = player;
        if (player.PlayerInput != null)
        {
            player.PlayerInput.OnInputTypeChange += promptHandler.HandleInputTag;
        }
    }

    private static bool IsPlayerCharacter(PlayerController player)
    {
        return player.NpcPartnerControl?.IsNpc != true;
    }

    private static string GetPlayerIdentifier(PlayerController player)
    {
        var identifiers = PlayersManager.PlayerIdentifiers;
        if (
            !IsPlayerCharacter(player)
            || identifiers == null
            || identifiers.Count < 2
            || player.PlayerInput == null
        )
        {
            return "";
        }

        for (var i = 0; i < identifiers.Count; i++)
        {
            if (identifiers[i] == player.PlayerInput.PlayerIdentifier)
                return $"P{i + 1}";
        }

        return "";
    }

    private void AnimateBanner(CharacterBanner banner, bool selected, bool isPlayerCharacter)
    {
        banner.Transition?.Kill();
        banner.Transition = CreateTween();
        banner.Transition.SetParallel(true);
        banner.Transition.SetTrans(Tween.TransitionType.Cubic);
        banner.Transition.SetEase(Tween.EaseType.Out);

        var isLarge = selected || isPlayerCharacter;
        var width = isLarge ? SelectedBannerWidth : UnselectedBannerWidth;
        var height = isLarge ? SelectedBannerHeight : UnselectedBannerHeight;
        banner.Transition.TweenProperty(
            banner.Row,
            "custom_minimum_size",
            new Vector2(350, height + 10),
            TransitionDuration
        );
        banner.Transition.TweenProperty(
            banner.Banner,
            "custom_minimum_size",
            new Vector2(width, height),
            TransitionDuration
        );
        banner.Transition.TweenProperty(
            banner.Artwork,
            "modulate:a",
            selected ? 1.0f : isPlayerCharacter ? 0.8f : 0.5f,
            TransitionDuration
        );
    }
}
