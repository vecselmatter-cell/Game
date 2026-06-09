using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;
using Microsoft.Xna.Framework.Media;

namespace GameMary;

public class Game1 : Game
{
    private const int WorldWidth = 1197;
    private const int WorldHeight = 896;
    private const float MaryScale = 0.25f;
    private const int MarySourceWidth = 181;
    private const int MarySourceHeight = 409;
    private const double FadeToFirstRoomSeconds = 0.85;
    private const double EndingBlackSeconds = 0.45;
    private const double EndingFadeSeconds = 1.6;
    private const double TransitionFadeSeconds = 0.3;
    private const double DoorTransitionMinimumSeconds = 0.95;
    private const double BadEndingTransitionMinimumSeconds = 1.15;
    private const double TransitionSoundPaddingSeconds = 0.2;
    private const string DoorCode = "9361";
    private const string CorrectPaintingChoice = "Белая";
    private const float RedLadySpeed = 115f;
    private const float MusicMaxVolume = 0.55f;
    private const float MusicFadeSpeed = 0.7f;
    private const float EffectVolume = 0.9f;
    private static readonly Rectangle MaryCalmPortraitSource = new(1, 1, 250, 300);
    private static readonly Rectangle MomSmilePortraitSource = new(1, 1, 250, 300);
    private static readonly Rectangle DadSmilePortraitSource = new(254, 304, 250, 300);
    private static readonly Rectangle MomNpcSource = new(192, 288, 48, 96);
    private static readonly Rectangle DadNpcSource = new(48, 288, 48, 96);
    private static readonly Rectangle ReceptionManNpcSource = new(240, 64, 24, 32);
    private static readonly Rectangle GalleryPainting4VisitorSource = new(192, 0, 24, 32);
    private static readonly Rectangle GalleryKnivesVisitorSource = new(96, 160, 24, 32);
    private static readonly Rectangle GalleryRoseVisitorSource = new(24, 224, 24, 32);
    private static readonly Rectangle MomNpcArea = new(680, 414, 58, 116);
    private static readonly Rectangle DadNpcArea = new(744, 414, 58, 116);
    private static readonly Rectangle ReceptionManNpcArea = new(612, 252, 80, 107);
    private static readonly Rectangle GalleryPainting4VisitorArea = new(925, 430, 72, 120);
    private static readonly Rectangle GalleryKnivesVisitorArea = new(650, 510, 72, 120);
    private static readonly Rectangle GalleryRoseVisitorArea = new(360, 438, 72, 120);
    private static readonly Rectangle RedLadyPortraitSource = new(1, 5, 87, 77);
    private static readonly Rectangle BlueLadyPortraitSource = new(572, 5, 88, 77);
    private static readonly Rectangle YellowLadyPortraitSource = new(573, 160, 88, 77);
    private static readonly Rectangle GreenLadyPortraitSource = new(574, 310, 87, 82);
    private static readonly Rectangle[] RedLadyEmergenceSources =
    {
        new(1, 5, 87, 77),
        new(92, 5, 87, 77),
        new(183, 4, 87, 98),
        new(279, 5, 88, 120),
        new(377, 14, 88, 99),
        new(476, 5, 87, 120)
    };
    private static readonly Rectangle[] RedLadyChaseSources =
    {
        new(274, 296, 98, 83),
        new(365, 296, 98, 83),
        new(456, 296, 98, 83)
    };
    private static readonly string[] PaintingChoiceOptions =
    {
        "Зеленая",
        "Коричневая",
        "Желтая",
        "Синяя",
        "Белая",
        "Красная"
    };

    private static readonly string[] IntroCutsceneLines =
    {
        "С днём рождения, Мэри!",
        "Ты рада, что мы пришли в галерею?\nТы же так хотела попасть сюда...",
        "Я вижу, что тебе нездоровится,\nвозьми мой платок",
        "Сейчас мы будем заполнять документы,\nне отходи далеко"
    };
    
    private static readonly Rectangle[] ReceptionBlockedAreas =
    {
        new(0, 0, WorldWidth, 322),      // верхняя стена
        new(0, 322, 116, 60),           // левый выступ стены
        new(0, 600, 116, 62),           // черный проход слева снизу
        new(0, 662, WorldWidth, 234),   // черная нижняя область
        new(475, 304, 55, 158),         // высокая часть стола
        new(480, 371, 298, 91),         // основная часть стола
        new(687, 490, 44, 42),          // мама перед стойкой
        new(751, 490, 44, 42),          // папа перед стойкой
        new(630, 337, 46, 35)           // мужчина за стойкой
    };

    private static readonly Interaction[] ReceptionInteractions =
    {
        new(MomNpcArea, "Я сейчас немного занята, Мэри", InteractionAction.MomDialog),
        new(DadNpcArea, "Подожди немного,\nа потом мы вместе рассмотрим\nвсе картины", InteractionAction.DadDialog)
    };

    private static readonly Rectangle[] Gallery1BlockedAreas =
    {
        new(0, 0, WorldWidth, 322),      // стена с картинами
        new(0, 662, 598, 234),          // черная нижняя область слева
        new(1079, 0, 118, WorldHeight), // черная правая стена
        new(742, 537, 193, 300),        // огражденный экспонат и табличка
        new(948, 505, 26, 40),          // посетитель перед картиной 
        new(673, 585, 26, 40)           // посетитель у экспоната "Ножи в спину"
    };
    
    private static readonly Interaction[] Gallery1Interactions =
    {
        new(new Rectangle(110, 300, 210, 350), "\"Застывшая слеза\""),
        new(new Rectangle(350, 300, 210, 350), "\"Дама в красном\""),
        new(new Rectangle(590, 300, 210, 350), "\"Натюрморт\""),
        new(new Rectangle(830, 300, 210, 350), "\"Проблема\""),
        new(new Rectangle(700, 500, 280, 380), "\"Ножи в спину\""),
        new(new Rectangle(900, 415, 120, 135), "Я так восхищён этими картинами,\nинтересно, о чём же думал автор,\nсоздавая такие шедевры", InteractionAction.ShowPlainDialog),
        new(new Rectangle(625, 490, 120, 135), "Я ничего не понимаю в искусстве,\nчто же автор хотел передать...", InteractionAction.ShowPlainDialog)
    };
    
    private static readonly Rectangle[] Gallery2BlockedAreas =
    {
        new(0, 0, 105, WorldHeight),     // черная левая стена
        new(105, 0, 307, 322),           // левая верхняя стена
        new(775, 0, 422, 322),           // правая верхняя стена с картиной
        new(0, 666, WorldWidth, 230),    // черная нижняя область
        new(106, 318, 222, 284),         // роза с ограждением
        new(383, 513, 26, 30)            // посетительница у розы
    };
    
    private static readonly Interaction[] Gallery2Interactions =
    {
        new(new Rectangle(300, 220, 170, 250), "\"Плененная красота\""),
        new(new Rectangle(830, 240, 240, 340), "\"Симптом\""),
        new(new Rectangle(340, 415, 130, 145), "Впервые вижу такой большой\nэкспонат вживую", InteractionAction.RoseVisitorDialog)
    };
    
    private static readonly Rectangle[] GalleryPaintingBlockedAreas =
    {
        new(0, 0, WorldWidth, 450),      // верхняя черная область и стена с картиной
        new(1125, 0, 72, WorldHeight),   // правая черная стена
        new(0, 700, WorldWidth, 196)     // нижняя черная область
    };
    
    private static readonly Interaction[] GalleryPaintingInteractions =
    {
        new(new Rectangle(500, 430, 210, 170), "\"Мир\" \nЭта картина какая-то странная, она меня пугает", InteractionAction.WorldPainting)
    };

    private static readonly Rectangle[] FirstRoomBlockedAreas =
    {
        new(0, 0, WorldWidth, 235),      // верхняя стена
        new(0, 0, 239, WorldHeight),     // черный фон слева
        new(962, 0, 235, WorldHeight),   // черный фон справа
        new(0, 597, WorldWidth, 299),    // черный фон снизу
        new(421, 180, 62, 150),          // дверь
        new(239, 235, 60, 305),          // коробки слева
        new(299, 235, 60, 185),          // коробки слева
        new(359, 300, 61, 121),          // коробка с цифрой 9
        new(299, 421, 61, 60),           // коробка слева снизу
        new(482, 482, 60, 60),           // коробки в центре
        new(542, 421, 60, 121),          // коробки в центре
        new(602, 421, 60, 176),          // коробки в центре
        new(662, 421, 60, 60),           // коробки в центре
        new(542, 542, 60, 55),           // коробки в центре снизу
        new(783, 302, 60, 60),           // коробки справа
        new(843, 302, 60, 180),          // коробки справа
        new(843, 482, 60, 60),           // коробки справа
        new(783, 542, 60, 55),           // коробки справа снизу
        new(843, 542, 60, 55),           // коробки справа снизу
        new(903, 235, 59, 362),          // правый стеллаж с коробками
        new(485, 248, 180, 112),         // манекены
        new(715, 248, 75, 112)           // мольберт
    };
    
    private static readonly Interaction[] FirstRoomInteractions =
    {
        new(new Rectangle(421, 180, 62, 150), "Введите четырехзначный код:", InteractionAction.DoorCode),
        new(new Rectangle(360, 310, 45, 50), "Внутри коробки, на дне,\nя вижу цифру 9"),
        new(new Rectangle(545, 425, 45, 50), "Внутри коробки, на дне,\nя вижу цифру 3"),
        new(new Rectangle(850, 360, 45, 50), "Внутри коробки, на дне,\nя вижу цифру 6"),
        new(new Rectangle(610, 545, 45, 45), "Внутри коробки, на дне,\nя вижу цифру 1"),
        new(new Rectangle(485, 248, 180, 112), "Эти манекены меня пугают"),
        new(new Rectangle(715, 248, 75, 112), "Мольберт... Интересно,\nа где художник?")
    };

    private static readonly Rectangle[] PaintingChoiceRoomBlockedAreas =
    {
        new(0, 0, WorldWidth, 430),      // верхняя черная область и стена
        new(0, 430, 530, 70),            // стена слева от двери
        new(625, 430, 572, 70),          // стена справа от двери
        new(540, 300, 70, 180),          // дверь
        new(0, 655, 540, 241),           // черная область снизу слева
        new(602, 655, 595, 241)          // черная область снизу справа
    };
    
    private static readonly Interaction[] PaintingChoiceRoomInteractions =
    {
        new(new Rectangle(530, 290, 100, 230), "", InteractionAction.PaintingChoiceDoor),
        new(new Rectangle(0, 230, 75, 270), "Мальчик в синем вон там,\nсправа от двери, говорит чистую правду!\nВыбирай его!", InteractionAction.ShowPlainDialog),
        new(new Rectangle(165, 230, 90, 270), "Среди нас троих на левой стене\nсразу две картины говорят правду!", InteractionAction.ShowPlainDialog),
        new(new Rectangle(345, 230, 90, 270), "Даже не думай выбирать девчонку\nв белом платье справа,\nона самая большая обманщица здесь!", InteractionAction.ShowPlainDialog),
        new(new Rectangle(705, 230, 90, 270), "Желтая картина на левой стене\nговорит чистую правду", InteractionAction.ShowPlainDialog),
        new(new Rectangle(885, 230, 90, 270), "Во всем этом зале только одна картина\nговорит правду. Если ты выберешь меня,\nзолотая дверь откроется", InteractionAction.ShowPlainDialog),
        new(new Rectangle(1070, 230, 90, 270), "Либо зеленая, либо оранжевая картина\nна левой стене говорит правду", InteractionAction.ShowPlainDialog)
    };

    private static readonly Rectangle BlueLadyPainting = new(245, 125, 90, 80);
    private static readonly Rectangle YellowLadyPainting = new(395, 125, 90, 80);
    private static readonly Rectangle GreenLadyPainting = new(545, 125, 90, 80);
    private static readonly Rectangle RedLadyPainting = new(695, 125, 90, 80);
    private static readonly Rectangle KeyRoomRightDoor = new(1040, 450, 90, 130);

    private static readonly Rectangle[] KeyRoomBlockedAreas =
    {
        new(0, 0, WorldWidth, 320),      // верхняя стена с картинами
        new(0, 0, 100, WorldHeight),     // черный фон слева
        new(1095, 0, 102, WorldHeight),  // черный фон справа
        new(0, 785, 570, 111),           // черный фон снизу слева
        new(640, 785, 557, 111),         // черный фон снизу справа
        new(480, 350, 210, 250)          // ограждение и статуя в центре
    };

    private static readonly Rectangle[] RedLadyBlockedAreas =
    {
        new(0, 0, WorldWidth, 320),
        new(0, 0, 100, WorldHeight),
        new(1095, 0, 102, WorldHeight),
        new(0, 785, 570, 111),
        new(640, 785, 557, 111),
        new(500, 410, 170, 190)
    };

    private static readonly Interaction[] KeyRoomInteractions =
    {
        new(BlueLadyPainting, "Дама в синем,\nона меня пугает"),
        new(YellowLadyPainting, "Дама в жёлтом,\nона меня пугает"),
        new(GreenLadyPainting, "Дама в зелёном,\nона меня пугает"),
        new(RedLadyPainting, "Дама в красном.", InteractionAction.RedLadyPainting),
        new(KeyRoomRightDoor, "", InteractionAction.KeyRoomDoor)
    };

    private static readonly Rectangle[] DirtyWorldRoomBlockedAreas =
    {
        new(0, 0, WorldWidth, 455),      // верх с картиной
        new(0, 0, 75, WorldHeight),      // черная область слева
        new(1110, 0, 87, WorldHeight),   // черная область справа
        new(0, 675, WorldWidth, 221)     // низ комнаты
    };

    private static readonly Interaction[] DirtyWorldRoomInteractions =
    {
        new(new Rectangle(535, 390, 130, 105), "", InteractionAction.DirtyWorldPainting)
    };
    
    private GraphicsDeviceManager _graphics;
    private SpriteBatch _spriteBatch;

    private Texture2D _receptionBg;
    private Texture2D _gallery1Bg;
    private Texture2D _gallery2Bg;
    private Texture2D _galleryPaintingBg;
    private Texture2D _firstRoomBg;
    private Texture2D _paintingChoiceRoomBg;
    private Texture2D _keyRoomBg;
    private Texture2D _dirtyWorldRoomBg;
    private Texture2D _enemyPaintings;
    private Texture2D _menuNewGameBg;
    private Texture2D _menuExitBg;
    private Texture2D _badEndingNewGameBg;
    private Texture2D _badEndingExitBg;
    private Texture2D _happyEndingNewGameBg;
    private Texture2D _happyEndingExitBg;
    private Texture2D _endingNewGameBg;
    private Texture2D _endingExitBg;
    private Texture2D _endingBg;
    private Texture2D _maryTexture;
    private Texture2D _npcPeople;
    private Texture2D _parentSprites;
    private Texture2D _maryPortraits;
    private Texture2D _parentPortraits;
    private Texture2D _pixel;
    private SpriteFont _dialogFont;
    private Song _introMusic;
    private Song _galleryMusic;
    private Song _darkGalleryMusic;
    private Song _redLadyMusic;
    private Song _happyEndingMusic;
    private Song _badEndingMusic;
    private SoundEffect _lockClickSound;
    private SoundEffect _doorOpenSound;
    private SoundEffect _keyDoorOpenSound;
    private SoundEffect _hitThudsSound;
    private Location _reception;
    private Location _gallery1;
    private Location _gallery2;
    private Location _galleryPainting;
    private Location _firstRoom;
    private Location _paintingChoiceRoom;
    private Location _keyRoom;
    private Location _dirtyWorldRoom;
    private LocationId _currentLocationId = LocationId.Reception;
    private MusicTrack _currentMusic = MusicTrack.None;
    private MusicTrack _nextMusic = MusicTrack.None;
    private MusicTrack _endingMusic = MusicTrack.None;
    private float _musicVolume;
    private KeyboardState _previousKeyboardState;
    private string _dialogText = "";
    private bool _isDialogOpen;
    private bool _dialogHasPortrait = true;
    private bool _interactRequested;
    private bool _isFadingToFirstRoom;
    private bool _startFadeAfterDialog;
    private bool _goToPaintingChoiceRoomAfterDialog;
    private bool _goToKeyRoomAfterDialog;
    private bool _goToDirtyWorldRoomAfterDialog;
    private bool _showMomSecondDialog;
    private bool _showRoseVisitorSecondDialog;
    private bool _showDirtyWorldSecondDialog;
    private bool _showDirtyWorldThirdDialog;
    private bool _startHappyEndingAfterDialog;
    private double _fadeTimer;
    private double _endingTimer;
    private double _transitionTimer;
    private double _transitionDuration;
    private GameScreen _gameScreen = GameScreen.MainMenu;
    private TransitionAction _transitionAction = TransitionAction.None;
    private MainMenuItem _selectedMenuItem = MainMenuItem.NewGame;
    private MainMenuItem _selectedEndingItem = MainMenuItem.NewGame;
    private DialogPortrait _dialogPortrait = DialogPortrait.Mary;
    private int _introCutsceneLine;
    private bool _isCodeInputOpen;
    private string _codeInputText = "";
    private string _codeInputMessage = "Введите четырехзначный код:";
    private bool _isPaintingChoiceOpen;
    private bool _showPaintingChoiceQuestionAfterDialog;
    private bool _openPaintingChoiceAfterDialog;
    private int _selectedPaintingChoice;
    private bool _redLadyWasTouched;
    private bool _redLadyIsEmerging;
    private bool _redLadyIsChasing;
    private bool _hasKeyRoomKey;
    private bool _showSecondRedLadyDialog;
    private bool _startRedLadyAfterDialog;
    private bool _redLadyLooksLeft;
    private Vector2 _redLadyPosition;
    private int _redLadyFrame;
    private double _redLadyFrameTimer;
    private Vector2 _redLadyStartMaryPosition;
    
    // Состояние Мэри
    private Vector2 _maryPosition;
    private int _currentFrame = 0;
    private double _frameTimer = 0;
    private double _fps = 10;
    private int _row = 0; // 0 - вниз, 1 - влево, 2 - вправо, 3 - вверх

    public Game1()
    {
        _graphics = new GraphicsDeviceManager(this);
        _graphics.PreferredBackBufferWidth = WorldWidth;
        _graphics.PreferredBackBufferHeight = WorldHeight;
        Content.RootDirectory = "Content";
        IsMouseVisible = true;
        Window.TextInput += OnTextInput;
    }

    protected override void Initialize()
    {
        _maryPosition = new Vector2(565, 520);
        base.Initialize();
    }

    protected override void LoadContent()
    {
        _spriteBatch = new SpriteBatch(GraphicsDevice);

        _maryTexture = Content.Load<Texture2D>("mary");
        _maryPortraits = Content.Load<Texture2D>("mary_portraits");
        _parentPortraits = Content.Load<Texture2D>("parents_portraits");
        _receptionBg = Content.Load<Texture2D>("reception");
        _gallery1Bg = Content.Load<Texture2D>("gallery_corridor_1");
        _gallery2Bg = Content.Load<Texture2D>("gallery_corridor_2");
        _galleryPaintingBg = Content.Load<Texture2D>("gallery_painting");
        _firstRoomBg = Content.Load<Texture2D>("first_room");
        _paintingChoiceRoomBg = Content.Load<Texture2D>("painting_choice_room");
        _keyRoomBg = Content.Load<Texture2D>("key_room");
        _dirtyWorldRoomBg = Content.Load<Texture2D>("dirty_world_room");
        _enemyPaintings = Content.Load<Texture2D>("enemy_paintings");
        _menuNewGameBg = Content.Load<Texture2D>("menu_new_game");
        _menuExitBg = Content.Load<Texture2D>("menu_exit");
        _badEndingNewGameBg = Content.Load<Texture2D>("bad_ending_new_game");
        _badEndingExitBg = Content.Load<Texture2D>("bad_ending_exit");
        _happyEndingNewGameBg = Content.Load<Texture2D>("happy_ending_new_game");
        _happyEndingExitBg = Content.Load<Texture2D>("happy_ending_exit");
        _endingNewGameBg = _badEndingNewGameBg;
        _endingExitBg = _badEndingExitBg;
        _endingBg = _endingNewGameBg;
        _npcPeople = Content.Load<Texture2D>("npc_people");
        _parentSprites = Content.Load<Texture2D>("parent_sprites");
        _introMusic = Content.Load<Song>("music_intro");
        _galleryMusic = Content.Load<Song>("music_gallery");
        _darkGalleryMusic = Content.Load<Song>("music_dark_gallery");
        _redLadyMusic = Content.Load<Song>("music_red_lady");
        _happyEndingMusic = Content.Load<Song>("music_happy_ending");
        _badEndingMusic = Content.Load<Song>("music_bad_ending");
        _lockClickSound = Content.Load<SoundEffect>("lock_click");
        _doorOpenSound = Content.Load<SoundEffect>("door_open");
        _keyDoorOpenSound = Content.Load<SoundEffect>("key_door_open");
        _hitThudsSound = Content.Load<SoundEffect>("hit_thuds");
        _dialogFont = Content.Load<SpriteFont>("dialog");
        _pixel = new Texture2D(GraphicsDevice, 1, 1);
        _pixel.SetData(new[] { Color.White });
        MediaPlayer.IsRepeating = true;
        MediaPlayer.Volume = 0f;
        
        _reception = new Location(_receptionBg, ReceptionBlockedAreas, ReceptionInteractions);
        _gallery1 = new Location(_gallery1Bg, Gallery1BlockedAreas, Gallery1Interactions);
        _gallery2 = new Location(_gallery2Bg, Gallery2BlockedAreas, Gallery2Interactions);
        _galleryPainting = new Location(_galleryPaintingBg, GalleryPaintingBlockedAreas, GalleryPaintingInteractions);
        _firstRoom = new Location(_firstRoomBg, FirstRoomBlockedAreas, FirstRoomInteractions);
        _paintingChoiceRoom = new Location(_paintingChoiceRoomBg, PaintingChoiceRoomBlockedAreas, PaintingChoiceRoomInteractions);
        _keyRoom = new Location(_keyRoomBg, KeyRoomBlockedAreas, KeyRoomInteractions);
        _dirtyWorldRoom = new Location(_dirtyWorldRoomBg, DirtyWorldRoomBlockedAreas, DirtyWorldRoomInteractions);
    }

    private Texture2D LoadTextureOrNull(string assetName)
    {
        try
        {
            return Content.Load<Texture2D>(assetName);
        }
        catch
        {
            return null;
        }
    }

    private MusicTrack GetNeededMusic()
    {
        if (_gameScreen == GameScreen.MainMenu || _gameScreen == GameScreen.IntroCutscene)
            return MusicTrack.Intro;

        if (_gameScreen == GameScreen.Ending)
            return _endingMusic;

        if (_gameScreen != GameScreen.Playing)
            return MusicTrack.None;

        if (_currentLocationId == LocationId.KeyRoom && _redLadyIsChasing)
            return MusicTrack.RedLady;

        if (_currentLocationId == LocationId.Reception ||
            _currentLocationId == LocationId.Gallery1 ||
            _currentLocationId == LocationId.Gallery2)
            return MusicTrack.Gallery;

        if (_currentLocationId == LocationId.FirstRoom ||
            _currentLocationId == LocationId.PaintingChoiceRoom ||
            _currentLocationId == LocationId.DirtyWorldRoom)
            return MusicTrack.DarkGallery;

        return MusicTrack.None;
    }

    private void SetMusic(MusicTrack nextMusic)
    {
        if (_nextMusic == nextMusic)
            return;

        _nextMusic = nextMusic;
    }

    private void UpdateMusic(GameTime gameTime)
    {
        float step = (float)gameTime.ElapsedGameTime.TotalSeconds * MusicFadeSpeed;

        if (_currentMusic != _nextMusic)
        {
            if (_musicVolume > 0f)
            {
                _musicVolume = MathHelper.Max(0f, _musicVolume - step);
                MediaPlayer.Volume = _musicVolume;
                return;
            }

            if (_nextMusic == MusicTrack.None)
            {
                MediaPlayer.Stop();
                _currentMusic = MusicTrack.None;
                return;
            }

            Song song = GetSong(_nextMusic);
            MediaPlayer.Stop();
            MediaPlayer.IsRepeating = true;
            MediaPlayer.Play(song);
            _currentMusic = _nextMusic;
            _musicVolume = 0f;
            MediaPlayer.Volume = 0f;
        }

        if (_currentMusic != MusicTrack.None && _musicVolume < MusicMaxVolume)
        {
            _musicVolume = MathHelper.Min(MusicMaxVolume, _musicVolume + step);
            MediaPlayer.Volume = _musicVolume;
        }
    }

    private Song GetSong(MusicTrack music)
    {
        if (music == MusicTrack.Gallery)
            return _galleryMusic;

        if (music == MusicTrack.DarkGallery)
            return _darkGalleryMusic;

        if (music == MusicTrack.RedLady)
            return _redLadyMusic;

        if (music == MusicTrack.HappyEnding)
            return _happyEndingMusic;

        if (music == MusicTrack.BadEnding)
            return _badEndingMusic;

        return _introMusic;
    }
    
    protected override void Update(GameTime gameTime)
    {
        var kstate = Keyboard.GetState();
        
        if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || kstate.IsKeyDown(Keys.Escape))
            Exit();
        
        bool interactPressed = _interactRequested || IsInteractPressed(kstate);
        _interactRequested = false;

        SetMusic(GetNeededMusic());
        UpdateMusic(gameTime);

        if (_gameScreen == GameScreen.MainMenu)
        {
            UpdateMainMenu(kstate, interactPressed);
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }

        if (_gameScreen == GameScreen.IntroCutscene)
        {
            UpdateIntroCutscene(interactPressed);
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }

        if (_gameScreen == GameScreen.Ending)
        {
            UpdateEnding(gameTime, kstate, interactPressed);
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }

        if (_gameScreen == GameScreen.Transition)
        {
            UpdateTransition(gameTime);
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }
        
        if (_isFadingToFirstRoom)
        {
            _fadeTimer -= gameTime.ElapsedGameTime.TotalSeconds;
            if (_fadeTimer <= 0)
                EnterFirstRoom();
            
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }

        if (_isCodeInputOpen)
        {
            UpdateCodeInput(kstate, interactPressed);
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }

        if (_isPaintingChoiceOpen)
        {
            UpdatePaintingChoice(kstate, interactPressed);
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }
        
        if (_isDialogOpen)
        {
            if (interactPressed)
            {
                _isDialogOpen = false;
                if (_showMomSecondDialog)
                {
                    _dialogText = "Не уходи далеко";
                    _dialogHasPortrait = true;
                    _dialogPortrait = DialogPortrait.Mom;
                    _showMomSecondDialog = false;
                    _isDialogOpen = true;
                }
                else if (_showRoseVisitorSecondDialog)
                {
                    _dialogText = "Аж дух захватывает";
                    _dialogHasPortrait = false;
                    _showRoseVisitorSecondDialog = false;
                    _isDialogOpen = true;
                }
                else if (_showSecondRedLadyDialog)
                {
                    _dialogText = "Мне кажется,\nя её где-то видела.";
                    _dialogHasPortrait = true;
                    _dialogPortrait = DialogPortrait.Mary;
                    _showSecondRedLadyDialog = false;
                    _startRedLadyAfterDialog = true;
                    _isDialogOpen = true;
                }
                else if (_startRedLadyAfterDialog)
                {
                    Rectangle maryFeet = GetMaryFeet(_maryPosition);
                    _redLadyStartMaryPosition = new Vector2(maryFeet.Center.X, maryFeet.Center.Y);
                    _redLadyWasTouched = true;
                    _startRedLadyAfterDialog = false;
                }
                else if (_showDirtyWorldSecondDialog)
                {
                    _dialogText = "Картина выглядит грязной,\nно, кажется, я могу протереть\nеё платком, что дала мне мама.";
                    _dialogHasPortrait = true;
                    _dialogPortrait = DialogPortrait.Mary;
                    _showDirtyWorldSecondDialog = false;
                    _showDirtyWorldThirdDialog = true;
                    _isDialogOpen = true;
                }
                else if (_showDirtyWorldThirdDialog)
                {
                    _dialogText = "Тогда я смогу вернуться\nв свой мир!";
                    _dialogHasPortrait = true;
                    _dialogPortrait = DialogPortrait.Mary;
                    _showDirtyWorldThirdDialog = false;
                    _startHappyEndingAfterDialog = true;
                    _isDialogOpen = true;
                }
                else if (_startHappyEndingAfterDialog)
                    StartHappyEnding();
                else if (_startFadeAfterDialog)
                    StartFirstRoomFade();
                else if (_showPaintingChoiceQuestionAfterDialog)
                    ShowPaintingChoiceQuestion();
                else if (_openPaintingChoiceAfterDialog)
                    OpenPaintingChoice();
                else if (_goToPaintingChoiceRoomAfterDialog)
                    StartDoorTransition(TransitionAction.EnterPaintingChoiceRoom, _doorOpenSound);
                else if (_goToKeyRoomAfterDialog)
                    StartDoorTransition(TransitionAction.EnterKeyRoom, _doorOpenSound);
                else if (_goToDirtyWorldRoomAfterDialog)
                    StartDoorTransition(TransitionAction.EnterDirtyWorldRoom, _keyDoorOpenSound);
            }
            
            _previousKeyboardState = kstate;
            base.Update(gameTime);
            return;
        }

        // 1. Управление
        float speed = 200f * (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 velocity = Vector2.Zero;

        if (kstate.IsKeyDown(Keys.Up)) { velocity.Y -= speed; _row = 1; }
        else if (kstate.IsKeyDown(Keys.Down)) { velocity.Y += speed; _row = 0; }

        if (kstate.IsKeyDown(Keys.Left)) { velocity.X -= speed; _row = 3; }
        else if (kstate.IsKeyDown(Keys.Right)) { velocity.X += speed; _row = 2; }

        // 2. Анимация
        if (velocity != Vector2.Zero)
        {
            _frameTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if (_frameTimer > 1 / _fps)
            {
                _currentFrame++;
                int maxFrames = (_row == 0 || _row == 1) ? 5 : 3;
                if (_currentFrame > maxFrames) _currentFrame = 0;
                _frameTimer = 0;
            }
        }
        else
        {
            _currentFrame = 0;
        }

        // 3. Физика и коллизии
        MoveMary(new Vector2(velocity.X, 0));
        MoveMary(new Vector2(0, velocity.Y));
        HandleLocationTransitions(velocity);
        UpdateRedLady(gameTime);
        
        if (interactPressed)
            TryInteract();

        _previousKeyboardState = kstate;

        base.Update(gameTime);
    }

    protected override void Draw(GameTime gameTime)
    {
        GraphicsDevice.Clear(Color.Black);

        _spriteBatch.Begin(samplerState: SamplerState.PointClamp);

        if (_gameScreen == GameScreen.MainMenu)
        {
            DrawMainMenu();
            _spriteBatch.End();
            base.Draw(gameTime);
            return;
        }

        if (_gameScreen == GameScreen.IntroCutscene)
        {
            DrawIntroCutscene();
            _spriteBatch.End();
            base.Draw(gameTime);
            return;
        }

        if (_gameScreen == GameScreen.Ending)
        {
            DrawEnding();
            _spriteBatch.End();
            base.Draw(gameTime);
            return;
        }

        _spriteBatch.Draw(CurrentLocation.Background, new Rectangle(0, 0, WorldWidth, WorldHeight), Color.White);

        if (_currentLocationId == LocationId.Reception)
            DrawReceptionNpcs();

        if (_currentLocationId == LocationId.Gallery1)
            DrawGallery1Npcs();

        if (_currentLocationId == LocationId.Gallery2)
            DrawGallery2Npcs();

        if (_currentLocationId == LocationId.KeyRoom)
            DrawKeyRoom();

        int startX = 78;
        int startY = 49;
        int maryWidth = 166;
        int stepX = 346;
        int actualFrameHeight = 409;
        int gapBetweenRows = 39;

        int currentRowY = startY + (_row * (actualFrameHeight + gapBetweenRows));
        
        Rectangle sourceRectangle = new Rectangle(
            (startX - 15) + (_currentFrame * stepX),
            currentRowY,
            maryWidth + 15,
            actualFrameHeight
        );

        _spriteBatch.Draw(
            _maryTexture,
            _maryPosition,
            sourceRectangle,
            Color.White,
            0f,
            Vector2.Zero,
            MaryScale, 
            SpriteEffects.None,
            0f
        );

        if (_currentLocationId == LocationId.KeyRoom)
            DrawRedLady();
        
        if (_isCodeInputOpen)
            DrawDialog(_codeInputMessage + "\n" + GetCodeInputLine());
        else if (_isPaintingChoiceOpen)
            DrawPaintingChoice();
        else if (_isDialogOpen)
            DrawDialog(_dialogText, _dialogHasPortrait);
        
        if (_isFadingToFirstRoom)
            _spriteBatch.Draw(_pixel, new Rectangle(0, 0, WorldWidth, WorldHeight), Color.Black);

        if (_gameScreen == GameScreen.Transition)
            DrawTransitionOverlay();

        _spriteBatch.End();

        base.Draw(gameTime);
    }

    private void UpdateMainMenu(KeyboardState keyboardState, bool interactPressed)
    {
        if (IsNewKeyPress(keyboardState, Keys.Up) || IsNewKeyPress(keyboardState, Keys.Down))
            SwitchMainMenuItem();

        if (!interactPressed)
            return;

        if (_selectedMenuItem == MainMenuItem.NewGame)
            StartIntroCutscene();
        else if (_selectedMenuItem == MainMenuItem.Exit)
            Exit();
    }

    private void SwitchMainMenuItem()
    {
        if (_selectedMenuItem == MainMenuItem.NewGame)
            _selectedMenuItem = MainMenuItem.Exit;
        else
            _selectedMenuItem = MainMenuItem.NewGame;
    }

    private void StartIntroCutscene()
    {
        _gameScreen = GameScreen.IntroCutscene;
        _introCutsceneLine = 0;
        _endingMusic = MusicTrack.None;
    }

    private void UpdateIntroCutscene(bool interactPressed)
    {
        if (!interactPressed)
            return;

        _introCutsceneLine++;
        if (_introCutsceneLine >= IntroCutsceneLines.Length)
            StartNewGame();
    }

    private void StartNewGame()
    {
        _gameScreen = GameScreen.Playing;
        _currentLocationId = LocationId.Reception;
        _maryPosition = new Vector2(565, 520);
        _row = 0;
        _currentFrame = 0;
        _frameTimer = 0;
        _dialogText = "";
        _isDialogOpen = false;
        _dialogPortrait = DialogPortrait.Mary;
        _isFadingToFirstRoom = false;
        _startFadeAfterDialog = false;
        _goToKeyRoomAfterDialog = false;
        _goToDirtyWorldRoomAfterDialog = false;
        _showMomSecondDialog = false;
        _showRoseVisitorSecondDialog = false;
        _showDirtyWorldSecondDialog = false;
        _showDirtyWorldThirdDialog = false;
        _startHappyEndingAfterDialog = false;
        _fadeTimer = 0;
        _endingTimer = 0;
        _transitionTimer = 0;
        _transitionDuration = 0;
        _transitionAction = TransitionAction.None;
        _selectedEndingItem = MainMenuItem.NewGame;
        _endingNewGameBg = _badEndingNewGameBg;
        _endingExitBg = _badEndingExitBg;
        _endingBg = _endingNewGameBg;
        _endingMusic = MusicTrack.None;
        _isCodeInputOpen = false;
        _codeInputText = "";
        _codeInputMessage = "Введите четырехзначный код:";
        _isPaintingChoiceOpen = false;
        _showPaintingChoiceQuestionAfterDialog = false;
        _openPaintingChoiceAfterDialog = false;
        _selectedPaintingChoice = 0;
        _dialogHasPortrait = true;
        _goToPaintingChoiceRoomAfterDialog = false;
        _redLadyWasTouched = false;
        _redLadyIsEmerging = false;
        _redLadyIsChasing = false;
        _hasKeyRoomKey = false;
        _showSecondRedLadyDialog = false;
        _startRedLadyAfterDialog = false;
        _redLadyLooksLeft = false;
        _redLadyFrame = 0;
        _redLadyFrameTimer = 0;
        _redLadyFrame = 0;
        _redLadyFrameTimer = 0;
        _introCutsceneLine = 0;
    }

    private void DrawMainMenu()
    {
        Texture2D menuTexture = _selectedMenuItem switch
        {
            MainMenuItem.NewGame => _menuNewGameBg,
            MainMenuItem.Exit => _menuExitBg,
            _ => _menuNewGameBg
        };

        DrawTextureToFit(menuTexture, Color.White);
    }

    private void UpdateEnding(GameTime gameTime, KeyboardState keyboardState, bool interactPressed)
    {
        _endingTimer += gameTime.ElapsedGameTime.TotalSeconds;

        if (_endingTimer < EndingBlackSeconds)
            return;

        if (IsNewKeyPress(keyboardState, Keys.Up) || IsNewKeyPress(keyboardState, Keys.Down))
            SwitchEndingItem();

        if (!interactPressed)
            return;

        if (_selectedEndingItem == MainMenuItem.NewGame)
            StartIntroCutscene();
        else
            Exit();
    }

    private void UpdateTransition(GameTime gameTime)
    {
        _transitionTimer += gameTime.ElapsedGameTime.TotalSeconds;
        if (_transitionTimer < _transitionDuration)
            return;

        CompleteTransition();
    }

    private void SwitchEndingItem()
    {
        if (_selectedEndingItem == MainMenuItem.NewGame)
            _selectedEndingItem = MainMenuItem.Exit;
        else
            _selectedEndingItem = MainMenuItem.NewGame;

        UpdateEndingBackground();
    }

    private void UpdateEndingBackground()
    {
        if (_selectedEndingItem == MainMenuItem.NewGame)
            _endingBg = _endingNewGameBg;
        else
            _endingBg = _endingExitBg;
    }

    private void DrawEnding()
    {
        if (_endingBg == null)
            return;

        double fadeTime = _endingTimer - EndingBlackSeconds;
        float alpha = MathHelper.Clamp((float)(fadeTime / EndingFadeSeconds), 0f, 1f);
        DrawTextureToFit(_endingBg, Color.White * alpha);
    }

    private void DrawTextureToFit(Texture2D texture, Color color)
    {
        float scale = (float)WorldWidth / texture.Width;
        float heightScale = (float)WorldHeight / texture.Height;
        if (heightScale < scale)
            scale = heightScale;

        int width = (int)(texture.Width * scale);
        int height = (int)(texture.Height * scale);
        int x = (WorldWidth - width) / 2;
        int y = (WorldHeight - height) / 2;

        _spriteBatch.Draw(texture, new Rectangle(x, y, width, height), color);
    }

    private void DrawIntroCutscene()
    {
        DrawDialogWithPortrait(IntroCutsceneLines[_introCutsceneLine], _parentPortraits, MomSmilePortraitSource);
    }

    private void DrawReceptionNpcs()
    {
        _spriteBatch.Draw(_npcPeople, ReceptionManNpcArea, ReceptionManNpcSource, Color.White);
        _spriteBatch.Draw(_parentSprites, MomNpcArea, MomNpcSource, Color.White);
        _spriteBatch.Draw(_parentSprites, DadNpcArea, DadNpcSource, Color.White);
    }

    private void DrawGallery1Npcs()
    {
        _spriteBatch.Draw(_npcPeople, GalleryPainting4VisitorArea, GalleryPainting4VisitorSource, Color.White);
        _spriteBatch.Draw(_npcPeople, GalleryKnivesVisitorArea, GalleryKnivesVisitorSource, Color.White);
    }

    private void DrawGallery2Npcs()
    {
        _spriteBatch.Draw(_npcPeople, GalleryRoseVisitorArea, GalleryRoseVisitorSource, Color.White);
    }

    private void UpdateCodeInput(KeyboardState keyboardState, bool interactPressed)
    {
        AddCodeDigitFromKeyboard(keyboardState);

        if (IsNewKeyPress(keyboardState, Keys.Back) && _codeInputText.Length > 0)
            _codeInputText = _codeInputText[..^1];

        if (!interactPressed)
            return;

        if (_codeInputText.Length < 4)
        {
            _codeInputMessage = "Нужно ввести 4 цифры:";
            return;
        }

        bool isCodeCorrect = _codeInputText == DoorCode;
        if (isCodeCorrect)
            PlayEffect(_lockClickSound);

        _isCodeInputOpen = false;
        _dialogText = isCodeCorrect
            ? "Я услышала щелчок,\nкажется, дверь открылась"
            : "Ничего не произошло";
        _dialogHasPortrait = true;
        _isDialogOpen = true;
        _goToPaintingChoiceRoomAfterDialog = isCodeCorrect;
    }

    private void UpdatePaintingChoice(KeyboardState keyboardState, bool interactPressed)
    {
        if (IsNewKeyPress(keyboardState, Keys.Up))
        {
            _selectedPaintingChoice--;
            if (_selectedPaintingChoice < 0)
                _selectedPaintingChoice = PaintingChoiceOptions.Length - 1;
        }
        else if (IsNewKeyPress(keyboardState, Keys.Down))
        {
            _selectedPaintingChoice++;
            if (_selectedPaintingChoice >= PaintingChoiceOptions.Length)
                _selectedPaintingChoice = 0;
        }

        if (!interactPressed)
            return;

        string chosenPainting = PaintingChoiceOptions[_selectedPaintingChoice];
        _isPaintingChoiceOpen = false;

        if (chosenPainting != CorrectPaintingChoice)
        {
            StartBadEndingWithHit();
            return;
        }

        PlayEffect(_lockClickSound);
        _goToKeyRoomAfterDialog = true;
        _dialogText = "Я услышала щелчок,\nкажется, дверь открылась";
        _dialogHasPortrait = true;
        _isDialogOpen = true;
    }

    private void AddCodeDigitFromKeyboard(KeyboardState keyboardState)
    {
        if (IsNewKeyPress(keyboardState, Keys.D0) || IsNewKeyPress(keyboardState, Keys.NumPad0)) AddCodeDigit('0');
        if (IsNewKeyPress(keyboardState, Keys.D1) || IsNewKeyPress(keyboardState, Keys.NumPad1)) AddCodeDigit('1');
        if (IsNewKeyPress(keyboardState, Keys.D2) || IsNewKeyPress(keyboardState, Keys.NumPad2)) AddCodeDigit('2');
        if (IsNewKeyPress(keyboardState, Keys.D3) || IsNewKeyPress(keyboardState, Keys.NumPad3)) AddCodeDigit('3');
        if (IsNewKeyPress(keyboardState, Keys.D4) || IsNewKeyPress(keyboardState, Keys.NumPad4)) AddCodeDigit('4');
        if (IsNewKeyPress(keyboardState, Keys.D5) || IsNewKeyPress(keyboardState, Keys.NumPad5)) AddCodeDigit('5');
        if (IsNewKeyPress(keyboardState, Keys.D6) || IsNewKeyPress(keyboardState, Keys.NumPad6)) AddCodeDigit('6');
        if (IsNewKeyPress(keyboardState, Keys.D7) || IsNewKeyPress(keyboardState, Keys.NumPad7)) AddCodeDigit('7');
        if (IsNewKeyPress(keyboardState, Keys.D8) || IsNewKeyPress(keyboardState, Keys.NumPad8)) AddCodeDigit('8');
        if (IsNewKeyPress(keyboardState, Keys.D9) || IsNewKeyPress(keyboardState, Keys.NumPad9)) AddCodeDigit('9');
    }

    private void AddCodeDigit(char digit)
    {
        if (_codeInputText.Length < 4)
            _codeInputText += digit;
    }

    private string GetCodeInputLine()
    {
        return _codeInputText.PadRight(4, '_');
    }
    
    private void MoveMary(Vector2 delta)
    {
        if (delta == Vector2.Zero)
            return;
        
        Vector2 nextPosition = _maryPosition + delta;
        nextPosition.X = MathHelper.Clamp(nextPosition.X, 0, WorldWidth - MarySourceWidth * MaryScale);
        nextPosition.Y = MathHelper.Clamp(nextPosition.Y, 0, WorldHeight - MarySourceHeight * MaryScale);

        if (!IsBlocked(nextPosition))
            _maryPosition = nextPosition;
    }
    
    private bool IsBlocked(Vector2 position)
    {
        Rectangle maryFeet = GetMaryFeet(position);
        if (_currentLocationId == LocationId.FirstRoom)
            maryFeet.Inflate(10, 4);

        foreach (Rectangle blockedArea in CurrentLocation.BlockedAreas)
        {
            if (maryFeet.Intersects(blockedArea))
                return true;
        }

        return false;
    }
    
    private static Rectangle GetMaryFeet(Vector2 position)
    {
        int drawWidth = (int)(MarySourceWidth * MaryScale);
        int drawHeight = (int)(MarySourceHeight * MaryScale);
        const int feetWidth = 24;
        const int feetHeight = 10;

        return new Rectangle(
            (int)position.X + (drawWidth - feetWidth) / 2,
            (int)position.Y + drawHeight - feetHeight - 4,
            feetWidth,
            feetHeight
        );
    }
    
    private void HandleLocationTransitions(Vector2 velocity)
    {
        Rectangle maryFeet = GetMaryFeet(_maryPosition);

        if (_currentLocationId == LocationId.Reception && velocity.X > 0 && maryFeet.Right >= WorldWidth - 20)
        {
            _currentLocationId = LocationId.Gallery1;
            _maryPosition = new Vector2(24, MathHelper.Clamp(_maryPosition.Y, 360, 560));
            _isDialogOpen = false;
        }
        else if (_currentLocationId == LocationId.Gallery1 && velocity.X < 0 && maryFeet.Left <= 20)
        {
            _currentLocationId = LocationId.Reception;
            _maryPosition = new Vector2(WorldWidth - MarySourceWidth * MaryScale - 80, MathHelper.Clamp(_maryPosition.Y, 360, 560));
            _isDialogOpen = false;
        }
        else if (_currentLocationId == LocationId.Gallery1 && velocity.Y > 0 && maryFeet.Bottom >= WorldHeight - 8)
        {
            _currentLocationId = LocationId.Gallery2;
            _maryPosition = new Vector2(MathHelper.Clamp(_maryPosition.X, 430, 725), 245);
            _isDialogOpen = false;
        }
        else if (_currentLocationId == LocationId.Gallery2 && velocity.Y < 0 && maryFeet.Top <= 322 && maryFeet.Center.X is >= 412 and <= 775)
        {
            _currentLocationId = LocationId.Gallery1;
            _maryPosition = new Vector2(630, 774);
            _isDialogOpen = false;
        }
        else if (_currentLocationId == LocationId.Gallery2 && velocity.X > 0 && maryFeet.Right >= WorldWidth - 20)
        {
            _currentLocationId = LocationId.GalleryPainting;
            _maryPosition = new Vector2(24, MathHelper.Clamp(_maryPosition.Y, 500, 610));
            _isDialogOpen = false;
        }
        else if (_currentLocationId == LocationId.GalleryPainting && velocity.X < 0 && maryFeet.Left <= 20)
        {
            _currentLocationId = LocationId.Gallery2;
            _maryPosition = new Vector2(WorldWidth - MarySourceWidth * MaryScale - 80, MathHelper.Clamp(_maryPosition.Y, 360, 560));
            _isDialogOpen = false;
        }
    }

    private void UpdateRedLady(GameTime gameTime)
    {
        if (_currentLocationId != LocationId.KeyRoom || !_redLadyWasTouched)
            return;

        Rectangle maryFeet = GetMaryFeet(_maryPosition);
        Vector2 maryFeetCenter = new(maryFeet.Center.X, maryFeet.Center.Y);
        Vector2 redPaintingCenter = new(RedLadyPainting.Center.X, RedLadyPainting.Bottom);

        if (_redLadyIsChasing && IsRedLadyTouchingMary(maryFeet))
        {
            StartBadEndingWithHit();
            return;
        }

        if (!_redLadyIsEmerging && !_redLadyIsChasing)
        {
            float distanceFromPainting = Vector2.DistanceSquared(maryFeetCenter, redPaintingCenter);
            float distanceFromStart = Vector2.DistanceSquared(maryFeetCenter, _redLadyStartMaryPosition);
            if (distanceFromPainting < 130 * 130 || distanceFromStart < 35 * 35)
                return;

            _redLadyIsEmerging = true;
            _redLadyFrame = 0;
            _redLadyFrameTimer = 0;
            return;
        }

        if (_redLadyIsEmerging)
        {
            _redLadyFrameTimer += gameTime.ElapsedGameTime.TotalSeconds;
            if (_redLadyFrameTimer <= 0.18)
                return;

            _redLadyFrame++;
            _redLadyFrameTimer = 0;
            if (_redLadyFrame < RedLadyEmergenceSources.Length)
                return;

            _redLadyIsEmerging = false;
            _redLadyIsChasing = true;
            _redLadyPosition = new Vector2(RedLadyPainting.X + 5, RedLadyPainting.Bottom + 110);
            _redLadyFrame = 0;
            return;
        }

        Vector2 ladyCenter = _redLadyPosition + new Vector2(45, 65);
        Vector2 direction = maryFeetCenter - ladyCenter;
        if (direction.LengthSquared() < 1)
            return;

        if (direction.X < -2)
            _redLadyLooksLeft = true;
        else if (direction.X > 2)
            _redLadyLooksLeft = false;

        direction.Normalize();
        float time = (float)gameTime.ElapsedGameTime.TotalSeconds;
        Vector2 step = direction * RedLadySpeed * time;
        MoveRedLady(new Vector2(step.X, 0));
        MoveRedLady(new Vector2(0, step.Y));

        if (IsRedLadyTouchingMary(maryFeet))
        {
            StartBadEndingWithHit();
            return;
        }

        _redLadyFrameTimer += gameTime.ElapsedGameTime.TotalSeconds;
        if (_redLadyFrameTimer > 0.16)
        {
            _redLadyFrame++;
            if (_redLadyFrame >= RedLadyChaseSources.Length)
                _redLadyFrame = 0;

            _redLadyFrameTimer = 0;
        }
    }

    private void MoveRedLady(Vector2 delta)
    {
        if (delta == Vector2.Zero)
            return;

        Vector2 nextPosition = _redLadyPosition + delta;
        if (!IsRedLadyBlocked(nextPosition))
            _redLadyPosition = nextPosition;
    }

    private static bool IsRedLadyBlocked(Vector2 position)
    {
        Rectangle feet = GetRedLadyFeet(position);
        foreach (Rectangle blockedArea in RedLadyBlockedAreas)
        {
            if (feet.Intersects(blockedArea))
                return true;
        }

        return false;
    }

    private static Rectangle GetRedLadyFeet(Vector2 position)
    {
        return new Rectangle((int)position.X + 35, (int)position.Y + 73, 20, 14);
    }

    private bool IsRedLadyTouchingMary(Rectangle maryFeet)
    {
        Rectangle redLadyArea = new Rectangle((int)_redLadyPosition.X + 12, (int)_redLadyPosition.Y + 34, 76, 48);
        return redLadyArea.Intersects(maryFeet);
    }
    
    private bool IsInteractPressed(KeyboardState keyboardState)
    {
        return IsNewKeyPress(keyboardState, Keys.E);
    }
    
    private void OnTextInput(object sender, TextInputEventArgs e)
    {
        if (e.Character is 'e' or 'E' or 'у' or 'У')
            _interactRequested = true;
    }
    
    private bool IsNewKeyPress(KeyboardState keyboardState, Keys key)
    {
        return keyboardState.IsKeyDown(key) && !_previousKeyboardState.IsKeyDown(key);
    }
    
    private void TryInteract()
    {
        Interaction? nearbyInteraction = GetNearbyInteraction();
        if (nearbyInteraction.HasValue)
        {
            RunInteraction(nearbyInteraction.Value);
            return;
        }
    }
    
    private Interaction? GetNearbyInteraction()
    {
        Rectangle maryFeet = GetMaryFeet(_maryPosition);
        Rectangle interactionReach = GetInteractionReach(maryFeet);
        Vector2 maryCenter = new(maryFeet.Center.X, maryFeet.Center.Y);
        Interaction? nearestInteraction = null;
        float nearestDistance = float.MaxValue;

        foreach (Interaction interaction in CurrentLocation.Interactions)
        {
            if (interactionReach.Intersects(interaction.Area))
            {
                Vector2 interactionCenter = new(interaction.Area.Center.X, interaction.Area.Center.Y);
                float distance = Vector2.DistanceSquared(maryCenter, interactionCenter);
                if (distance < nearestDistance)
                {
                    nearestDistance = distance;
                    nearestInteraction = interaction;
                }
            }
        }
        return nearestInteraction;
    }

    private Rectangle GetInteractionReach(Rectangle maryFeet)
    {
        if (_currentLocationId == LocationId.FirstRoom || _currentLocationId == LocationId.PaintingChoiceRoom ||
            _currentLocationId == LocationId.KeyRoom || _currentLocationId == LocationId.DirtyWorldRoom)
        {
            int reach = _currentLocationId == LocationId.KeyRoom ? 170 : 120;
            int size = _currentLocationId == LocationId.FirstRoom ? 28 : 18;
            
            if (_row == 1)
                return new Rectangle(maryFeet.Center.X - size / 2, maryFeet.Top - reach, size, reach);
            if (_row == 0)
                return new Rectangle(maryFeet.Center.X - size / 2, maryFeet.Bottom, size, reach);
            if (_row == 3)
                return new Rectangle(maryFeet.Left - reach, maryFeet.Center.Y - size / 2, reach, size);
            
            return new Rectangle(maryFeet.Right, maryFeet.Center.Y - size / 2, reach, size);
        }

        if (_currentLocationId == LocationId.Reception)
        {
            const int reach = 95;
            const int size = 42;
            
            if (_row == 1)
                return new Rectangle(maryFeet.Center.X - size / 2, maryFeet.Top - reach, size, reach);
            if (_row == 0)
                return new Rectangle(maryFeet.Center.X - size / 2, maryFeet.Bottom, size, reach / 2);
            if (_row == 3)
                return new Rectangle(maryFeet.Left - reach / 2, maryFeet.Center.Y - size / 2, reach / 2, size);
            
            return new Rectangle(maryFeet.Right, maryFeet.Center.Y - size / 2, reach / 2, size);
        }

        return new Rectangle(maryFeet.X - 90, maryFeet.Y - 140, maryFeet.Width + 180, maryFeet.Height + 220);
    }
    
    private void RunInteraction(Interaction interaction)
    {
        _dialogPortrait = DialogPortrait.Mary;
        
        if (interaction.Action == InteractionAction.MomDialog)
        {
            _dialogText = interaction.Title;
            _dialogHasPortrait = true;
            _dialogPortrait = DialogPortrait.Mom;
            _showMomSecondDialog = true;
            _isDialogOpen = true;
            return;
        }

        if (interaction.Action == InteractionAction.DadDialog)
        {
            _dialogText = interaction.Title;
            _dialogHasPortrait = true;
            _dialogPortrait = DialogPortrait.Dad;
            _isDialogOpen = true;
            return;
        }

        if (interaction.Action == InteractionAction.RoseVisitorDialog)
        {
            _dialogText = interaction.Title;
            _dialogHasPortrait = false;
            _showRoseVisitorSecondDialog = true;
            _isDialogOpen = true;
            return;
        }

        if (interaction.Action == InteractionAction.WorldPainting)
        {
            _dialogText = interaction.Title;
            _dialogHasPortrait = true;
            _startFadeAfterDialog = true;
            _isDialogOpen = true;
            return;
        }

        if (interaction.Action == InteractionAction.DoorCode)
        {
            _codeInputText = "";
            _codeInputMessage = "Введите четырехзначный код:";
            _isCodeInputOpen = true;
            _isDialogOpen = false;
            return;
        }

        if (interaction.Action == InteractionAction.PaintingChoiceDoor)
        {
            _dialogText = "И лишь разгадав секрет картин\nты сможешь пройти дальше.";
            _dialogHasPortrait = true;
            _isDialogOpen = true;
            _showPaintingChoiceQuestionAfterDialog = true;
            return;
        }

        if (interaction.Action == InteractionAction.RedLadyPainting)
        {
            if (_redLadyIsChasing && !_hasKeyRoomKey)
            {
                _hasKeyRoomKey = true;
                _dialogText = "Я нашла маленький ключ";
            }
            else if (!_redLadyWasTouched && !_redLadyIsEmerging)
            {
                _dialogText = interaction.Title;
                _showSecondRedLadyDialog = true;
            }
            else
            {
                _dialogText = _hasKeyRoomKey
                    ? "Здесь больше ничего нет"
                    : "Она будто смотрит на меня...";
            }

            _dialogHasPortrait = true;
            _isDialogOpen = true;
            return;
        }

        if (interaction.Action == InteractionAction.KeyRoomDoor)
        {
            _dialogText = _hasKeyRoomKey
                ? "Ура, ключ подходит,\nя открыла дверь"
                : "Закрыто, нужен ключ...";
            _dialogHasPortrait = true;
            _isDialogOpen = true;
            _goToDirtyWorldRoomAfterDialog = _hasKeyRoomKey;
            return;
        }

        if (interaction.Action == InteractionAction.DirtyWorldPainting)
        {
            _dialogText = "\"Мир\"";
            _dialogHasPortrait = true;
            _showDirtyWorldSecondDialog = true;
            _showDirtyWorldThirdDialog = false;
            _startHappyEndingAfterDialog = false;
            _isDialogOpen = true;
            return;
        }

        _dialogText = interaction.Title;
        _dialogHasPortrait = interaction.Action != InteractionAction.ShowPlainDialog;
        _isDialogOpen = true;
    }

    private void ShowPaintingChoiceQuestion()
    {
        _dialogText = "Какая картина говорит правду?";
        _dialogHasPortrait = true;
        _isDialogOpen = true;
        _showPaintingChoiceQuestionAfterDialog = false;
        _openPaintingChoiceAfterDialog = true;
    }

    private void OpenPaintingChoice()
    {
        _selectedPaintingChoice = 0;
        _isPaintingChoiceOpen = true;
        _openPaintingChoiceAfterDialog = false;
    }
    
    private void StartFirstRoomFade()
    {
        _isFadingToFirstRoom = true;
        _startFadeAfterDialog = false;
        _fadeTimer = FadeToFirstRoomSeconds;
    }

    private void StartDoorTransition(TransitionAction action, SoundEffect sound)
    {
        StartTransition(action, sound, DoorTransitionMinimumSeconds);
    }

    private void StartBadEndingWithHit()
    {
        if (_gameScreen is GameScreen.Transition or GameScreen.Ending)
            return;

        StartTransition(TransitionAction.BadEnding, _hitThudsSound, BadEndingTransitionMinimumSeconds);
    }

    private void StartTransition(TransitionAction action, SoundEffect sound, double minimumSeconds)
    {
        _gameScreen = GameScreen.Transition;
        _transitionAction = action;
        _transitionTimer = 0;
        _transitionDuration = System.Math.Max(minimumSeconds, PlayEffect(sound) + TransitionSoundPaddingSeconds);
        _isDialogOpen = false;
        _isCodeInputOpen = false;
        _isPaintingChoiceOpen = false;
    }

    private void CompleteTransition()
    {
        TransitionAction action = _transitionAction;
        _transitionAction = TransitionAction.None;
        _transitionTimer = 0;
        _transitionDuration = 0;

        if (action == TransitionAction.BadEnding)
        {
            StartBadEnding();
            return;
        }

        _gameScreen = GameScreen.Playing;

        if (action == TransitionAction.EnterPaintingChoiceRoom)
            EnterPaintingChoiceRoom();
        else if (action == TransitionAction.EnterKeyRoom)
            EnterKeyRoom();
        else if (action == TransitionAction.EnterDirtyWorldRoom)
            EnterDirtyWorldRoom();
    }

    private double PlayEffect(SoundEffect sound)
    {
        sound.Play(EffectVolume, 0f, 0f);
        return sound.Duration.TotalSeconds;
    }

    private void StartBadEnding()
    {
        _endingMusic = MusicTrack.BadEnding;
        StartEnding(_badEndingNewGameBg, _badEndingExitBg);
    }

    private void StartHappyEnding()
    {
        _endingMusic = MusicTrack.HappyEnding;
        StartEnding(_happyEndingNewGameBg, _happyEndingExitBg);
        _startHappyEndingAfterDialog = false;
    }

    private void StartEnding(Texture2D newGameTexture, Texture2D exitTexture)
    {
        _gameScreen = GameScreen.Ending;
        _endingNewGameBg = newGameTexture;
        _endingExitBg = exitTexture;
        _selectedEndingItem = MainMenuItem.NewGame;
        UpdateEndingBackground();
        _endingTimer = 0;
        _isDialogOpen = false;
        _isCodeInputOpen = false;
        _isPaintingChoiceOpen = false;
        _redLadyIsChasing = false;
        _redLadyIsEmerging = false;
    }
    
    private void EnterFirstRoom()
    {
        _currentLocationId = LocationId.FirstRoom;
        _maryPosition = new Vector2(600, 300);
        _row = 3;
        _dialogText = "Где я?";
        _isDialogOpen = true;
        _isFadingToFirstRoom = false;
        _isCodeInputOpen = false;
    }

    private void EnterPaintingChoiceRoom()
    {
        _currentLocationId = LocationId.PaintingChoiceRoom;
        _maryPosition = new Vector2(540, 630);
        _row = 1;
        _goToPaintingChoiceRoomAfterDialog = false;
        _goToKeyRoomAfterDialog = false;
        _isDialogOpen = false;
        _isCodeInputOpen = false;
        _isPaintingChoiceOpen = false;
        _showPaintingChoiceQuestionAfterDialog = false;
        _openPaintingChoiceAfterDialog = false;
    }

    private void EnterKeyRoom()
    {
        _currentLocationId = LocationId.KeyRoom;
        _maryPosition = new Vector2(585, 690);
        _row = 1;
        _goToKeyRoomAfterDialog = false;
        _isDialogOpen = false;
        _isCodeInputOpen = false;
        _isPaintingChoiceOpen = false;
        _redLadyWasTouched = false;
        _redLadyIsEmerging = false;
        _redLadyIsChasing = false;
        _hasKeyRoomKey = false;
        _showSecondRedLadyDialog = false;
        _startRedLadyAfterDialog = false;
        _redLadyLooksLeft = false;
        _redLadyFrame = 0;
        _redLadyFrameTimer = 0;
        _redLadyStartMaryPosition = Vector2.Zero;
        _redLadyPosition = new Vector2(RedLadyPainting.X + 5, RedLadyPainting.Bottom + 110);
    }

    private void EnterDirtyWorldRoom()
    {
        _currentLocationId = LocationId.DirtyWorldRoom;
        _maryPosition = new Vector2(82, 470);
        _row = 2;
        _goToDirtyWorldRoomAfterDialog = false;
        _showDirtyWorldSecondDialog = false;
        _showDirtyWorldThirdDialog = false;
        _isDialogOpen = false;
        _isCodeInputOpen = false;
        _isPaintingChoiceOpen = false;
        _redLadyWasTouched = false;
        _redLadyIsEmerging = false;
        _redLadyIsChasing = false;
    }

    private void DrawKeyRoom()
    {
        DrawKeyRoomPaintings();
    }

    private void DrawKeyRoomPaintings()
    {
        DrawLadyPainting(BlueLadyPainting, BlueLadyPortraitSource, false);
        DrawLadyPainting(YellowLadyPainting, YellowLadyPortraitSource, false);
        DrawLadyPainting(GreenLadyPainting, GreenLadyPortraitSource, false);
        DrawLadyPainting(RedLadyPainting, RedLadyPortraitSource, _redLadyIsChasing || _hasKeyRoomKey);
    }

    private void DrawLadyPainting(Rectangle frame, Rectangle source, bool isEmpty)
    {
        if (isEmpty)
        {
            DrawFilledRectangle(frame, new Color(210, 190, 15));
            DrawFilledRectangle(new Rectangle(frame.X + 5, frame.Y + 5, frame.Width - 10, frame.Height - 10), Color.Black);
            if (!_hasKeyRoomKey)
            {
                DrawFilledRectangle(new Rectangle(frame.Center.X - 5, frame.Center.Y + 10, 28, 8), new Color(245, 220, 80));
                DrawFilledRectangle(new Rectangle(frame.Center.X + 14, frame.Center.Y + 2, 8, 8), new Color(245, 220, 80));
                DrawFilledRectangle(new Rectangle(frame.Center.X + 24, frame.Center.Y + 9, 5, 5), new Color(245, 220, 80));
            }
            return;
        }

        _spriteBatch.Draw(_enemyPaintings, frame, source, Color.White);
    }

    private void DrawRedLady()
    {
        if (_redLadyIsEmerging)
        {
            Rectangle source = RedLadyEmergenceSources[_redLadyFrame];
            Rectangle emergeDestination = new(RedLadyPainting.X, RedLadyPainting.Y, source.Width, source.Height);
            _spriteBatch.Draw(_enemyPaintings, emergeDestination, source, Color.White);
            return;
        }

        if (!_redLadyIsChasing)
            return;

        Rectangle chaseDestination = new((int)_redLadyPosition.X, (int)_redLadyPosition.Y, 90, 90);
        SpriteEffects effect = _redLadyLooksLeft ? SpriteEffects.FlipHorizontally : SpriteEffects.None;
        _spriteBatch.Draw(_enemyPaintings, chaseDestination, RedLadyChaseSources[_redLadyFrame], Color.White, 0f, Vector2.Zero, effect, 0f);
    }

    private void DrawDialog(string text, bool hasPortrait = true)
    {
        if (!hasPortrait)
        {
            DrawPlainDialog(text);
            return;
        }

        Texture2D portraitTexture = _maryPortraits;
        Rectangle portraitSource = MaryCalmPortraitSource;
        
        if (_dialogPortrait == DialogPortrait.Mom)
        {
            portraitTexture = _parentPortraits;
            portraitSource = MomSmilePortraitSource;
        }
        else if (_dialogPortrait == DialogPortrait.Dad)
        {
            portraitTexture = _parentPortraits;
            portraitSource = DadSmilePortraitSource;
        }
        
        DrawDialogWithPortrait(text, portraitTexture, portraitSource);
    }

    private void DrawDialogWithPortrait(string text, Texture2D portraitTexture, Rectangle portraitSource)
    {
        Rectangle portraitPanel = new Rectangle(28, WorldHeight - 226, 178, 204);
        Rectangle textPanel = new Rectangle(220, WorldHeight - 206, WorldWidth - 248, 174);

        DrawPanel(portraitPanel);
        DrawPanel(textPanel);
        
        _spriteBatch.Draw(
            portraitTexture,
            new Rectangle(portraitPanel.X + 8, portraitPanel.Y + 8, portraitPanel.Width - 16, portraitPanel.Height - 16),
            portraitSource,
            Color.White
        );
        
        _spriteBatch.DrawString(_dialogFont, text, new Vector2(textPanel.X + 34, textPanel.Y + 30), Color.White);
    }

    private void DrawPlainDialog(string text)
    {
        Rectangle textPanel = new Rectangle(70, WorldHeight - 210, WorldWidth - 140, 170);
        DrawPanel(textPanel);
        _spriteBatch.DrawString(_dialogFont, text, new Vector2(textPanel.X + 34, textPanel.Y + 30), Color.White);
    }

    private void DrawPaintingChoice()
    {
        Rectangle portraitPanel = new Rectangle(28, WorldHeight - 226, 178, 204);
        Rectangle textPanel = new Rectangle(220, WorldHeight - 314, WorldWidth - 248, 286);
        DrawPanel(portraitPanel);
        DrawPanel(textPanel);

        _spriteBatch.Draw(
            _maryPortraits,
            new Rectangle(portraitPanel.X + 8, portraitPanel.Y + 8, portraitPanel.Width - 16, portraitPanel.Height - 16),
            MaryCalmPortraitSource,
            Color.White
        );

        for (int i = 0; i < PaintingChoiceOptions.Length; i++)
        {
            string marker = i == _selectedPaintingChoice ? "> " : "  ";
            Vector2 position = new(textPanel.X + 34, textPanel.Y + 26 + i * 40);
            _spriteBatch.DrawString(_dialogFont, marker + PaintingChoiceOptions[i], position, Color.White);
        }
    }
    
    private void DrawPanel(Rectangle panel)
    {
        DrawFilledRectangle(panel, Color.Black * 0.82f);
        DrawFilledRectangle(new Rectangle(panel.X, panel.Y, panel.Width, 4), new Color(153, 93, 24));
        DrawFilledRectangle(new Rectangle(panel.X, panel.Bottom - 4, panel.Width, 4), new Color(153, 93, 24));
        DrawFilledRectangle(new Rectangle(panel.X, panel.Y, 4, panel.Height), new Color(153, 93, 24));
        DrawFilledRectangle(new Rectangle(panel.Right - 4, panel.Y, 4, panel.Height), new Color(153, 93, 24));
        DrawFilledRectangle(new Rectangle(panel.X + 4, panel.Y + 4, panel.Width - 8, 2), new Color(238, 196, 64));
        DrawFilledRectangle(new Rectangle(panel.X + 4, panel.Bottom - 6, panel.Width - 8, 2), new Color(238, 196, 64));
        DrawFilledRectangle(new Rectangle(panel.X + 4, panel.Y + 4, 2, panel.Height - 8), new Color(238, 196, 64));
        DrawFilledRectangle(new Rectangle(panel.Right - 6, panel.Y + 4, 2, panel.Height - 8), new Color(238, 196, 64));
    }
    
    private void DrawFilledRectangle(Rectangle rectangle, Color color)
    {
        _spriteBatch.Draw(_pixel, rectangle, color);
    }

    private void DrawTransitionOverlay()
    {
        float alpha = MathHelper.Clamp((float)(_transitionTimer / TransitionFadeSeconds), 0f, 1f);
        _spriteBatch.Draw(_pixel, new Rectangle(0, 0, WorldWidth, WorldHeight), Color.Black * alpha);
    }
    
    private Location CurrentLocation => _currentLocationId switch
    {
        LocationId.Reception => _reception,
        LocationId.Gallery1 => _gallery1,
        LocationId.Gallery2 => _gallery2,
        LocationId.GalleryPainting => _galleryPainting,
        LocationId.FirstRoom => _firstRoom,
        LocationId.PaintingChoiceRoom => _paintingChoiceRoom,
        LocationId.KeyRoom => _keyRoom,
        LocationId.DirtyWorldRoom => _dirtyWorldRoom,
        _ => _reception
    };
    
    private enum LocationId
    {
        Reception,
        Gallery1,
        Gallery2,
        GalleryPainting,
        FirstRoom,
        PaintingChoiceRoom,
        KeyRoom,
        DirtyWorldRoom
    }

    private enum GameScreen
    {
        MainMenu,
        IntroCutscene,
        Playing,
        Transition,
        Ending
    }

    private enum TransitionAction
    {
        None,
        EnterPaintingChoiceRoom,
        EnterKeyRoom,
        EnterDirtyWorldRoom,
        BadEnding
    }

    private enum MusicTrack
    {
        None,
        Intro,
        Gallery,
        DarkGallery,
        RedLady,
        HappyEnding,
        BadEnding
    }

    private enum MainMenuItem
    {
        NewGame,
        Exit
    }

    private enum DialogPortrait
    {
        Mary,
        Mom,
        Dad
    }
    
    private sealed class Location
    {
        public Location(Texture2D background, Rectangle[] blockedAreas, Interaction[] interactions)
        {
            Background = background;
            BlockedAreas = blockedAreas;
            Interactions = interactions;
        }

        public Texture2D Background { get; }
        public Rectangle[] BlockedAreas { get; }
        public Interaction[] Interactions { get; }
    }
    
    private readonly struct Interaction
    {
        public Interaction(Rectangle area, string title, InteractionAction action = InteractionAction.ShowDialog)
        {
            Area = area;
            Title = title;
            Action = action;
        }

        public Rectangle Area { get; }
        public string Title { get; }
        public InteractionAction Action { get; }
    }
    
    private enum InteractionAction
    {
        ShowDialog,
        ShowPlainDialog,
        WorldPainting,
        DoorCode,
        PaintingChoiceDoor,
        KeyRoomDoor,
        RedLadyPainting,
        DirtyWorldPainting,
        MomDialog,
        DadDialog,
        RoseVisitorDialog
    }
}
