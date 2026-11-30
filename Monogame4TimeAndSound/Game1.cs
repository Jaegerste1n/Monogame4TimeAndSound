using Microsoft.Xna.Framework;
using Microsoft.Xna.Framework.Audio;
using Microsoft.Xna.Framework.Graphics;
using Microsoft.Xna.Framework.Input;

namespace Monogame4TimeAndSound
{
    public class Game1 : Game
    {
        private GraphicsDeviceManager _graphics;
        private SpriteBatch _spriteBatch;
        Rectangle window;
        SpriteFont bombFont;
        Texture2D bombTexture, pliersTexture, boomTexture, houseTexture;
        Rectangle bombRect, pliersRect, resetRect, wireRect;
        SoundEffect explosion;
        SoundEffectInstance explosionInstance;
        float seconds = 0;
        MouseState mouseState;
        bool exploded, defused;

        public Game1()
        {
            _graphics = new GraphicsDeviceManager(this);
            Content.RootDirectory = "Content";
            IsMouseVisible = true;
        }

        protected override void Initialize()
        {
            window = new Rectangle(0, 0, 800, 500);
            bombRect = new Rectangle(50, 50, 700, 400);
            pliersRect = new Rectangle(10, 10, 0, 0);
            resetRect = new Rectangle(253, 133, 10, 12);
            wireRect = new Rectangle(710, 160, 50, 100);
            exploded = false;
            _graphics.PreferredBackBufferWidth = window.Width;
            _graphics.PreferredBackBufferHeight = window.Height;
            _graphics.ApplyChanges();
            // TODO: Add your initialization logic here

            base.Initialize();
        }

        protected override void LoadContent()
        {
            _spriteBatch = new SpriteBatch(GraphicsDevice);
            bombTexture = Content.Load<Texture2D>("bomb");
            boomTexture = Content.Load<Texture2D>("boom");
            houseTexture = Content.Load<Texture2D>("house");
            pliersTexture = Content.Load<Texture2D>("pliers");
            bombFont = Content.Load<SpriteFont>("bombFont");
            explosion = Content.Load<SoundEffect>("explosion");
            explosionInstance = explosion.CreateInstance();

            // TODO: use this.Content to load your game content here
        }

        protected override void Update(GameTime gameTime)
        {
            if (GamePad.GetState(PlayerIndex.One).Buttons.Back == ButtonState.Pressed || Keyboard.GetState().IsKeyDown(Keys.Escape))


                this.Window.Title = mouseState.Position.ToString();
            mouseState = Mouse.GetState();
            seconds += (float)gameTime.ElapsedGameTime.TotalSeconds;
            if (!defused)
            {
                if (seconds >= 10 && !exploded)
                {
                    seconds = 0f;
                    explosionInstance.Play();
                    exploded = true;
                }
                if (mouseState.LeftButton == ButtonState.Pressed && resetRect.Contains(mouseState.Position))
                {

                    seconds = 0f;
                }
                if (exploded && explosionInstance.State == SoundState.Stopped)
                {
                    Exit();
                }
                if (mouseState.LeftButton == ButtonState.Pressed && wireRect.Contains(mouseState.Position))
                {
                    defused = true;
                    seconds = 0f;
                }
                if (exploded && explosionInstance.State == SoundState.Stopped)
                {
                    Exit();
                }
            }
            
            pliersRect = new Rectangle(mouseState.X, mouseState.Y, 110, 110);


            // TODO: Add your update logic here

            base.Update(gameTime);
        }

        protected override void Draw(GameTime gameTime)
        {
            GraphicsDevice.Clear(Color.Black);
            _spriteBatch.Begin();
            if (exploded == false)
            {
                _spriteBatch.Draw(bombTexture, bombRect, Color.White);
                if (!defused)
                {
                   _spriteBatch.DrawString(bombFont, seconds.ToString("0.00"), new Vector2(270, 200), Color.Black);
                }
               
            }
            else
            {
                _spriteBatch.Draw(boomTexture, bombRect, Color.White);
            }
            _spriteBatch.Draw(pliersTexture, pliersRect, Color.White);
            


            _spriteBatch.End();

            // TODO: Add your drawing code here

            base.Draw(gameTime);
        }
    }
}
