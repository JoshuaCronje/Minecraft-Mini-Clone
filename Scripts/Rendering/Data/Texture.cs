using MineCrap.Enums;

namespace MineCrap.Rendering.Data
{
    internal abstract class Texture
    {
        protected string bottom = string.Empty;
        protected string top = string.Empty;
        protected string left = string.Empty;
        protected string right = string.Empty;
        protected string front = string.Empty;
        protected string back = string.Empty;

        protected abstract void Set();

        protected void UpdateTextures(string texture1, string texture2, string texture3, string texture4, string texture5, string texture6)
        {
            bottom = texture1;
            top = texture2;
            left = texture3;
            right = texture4;
            front = texture5;
            back = texture6;
        }

        internal class AllSides : Texture
        {
            internal string texture = string.Empty;

            protected override void Set()
            {
                UpdateTextures(texture, texture, texture, texture, texture, texture);
            }

            internal void ChangeTexture(string newTexture)
            {
                string path = Path.Combine("Assets", "Images", newTexture);

                texture = path;
                Set();
            }
        }

        internal class Custom : Texture
        {
            internal string bottomTexture = string.Empty;
            internal string topTexture = string.Empty;
            internal string leftTexture = string.Empty;
            internal string rightTexture = string.Empty;
            internal string frontTexture = string.Empty;
            internal string backTexture = string.Empty;

            protected override void Set()
            {
                UpdateTextures(bottomTexture, topTexture, leftTexture, rightTexture, frontTexture, backTexture);
            }

            internal void ChangeTexture(string b1, string t, string l, string r, string f, string b2)
            {
                string path1 = Path.Combine("Assets", "Images", b1);
                string path2 = Path.Combine("Assets", "Images", t);
                string path3 = Path.Combine("Assets", "Images", l);
                string path4 = Path.Combine("Assets", "Images", r);
                string path5 = Path.Combine("Assets", "Images", f);
                string path6 = Path.Combine("Assets", "Images", b2);

                bottomTexture = path1;
                topTexture = path2;
                leftTexture = path3;
                rightTexture = path4;
                frontTexture = path5;
                backTexture = path6;

                Set();
            }
        }

        internal class GrassBlock : Texture
        {
            internal string bottomTexture = string.Empty;
            internal string topTexture = string.Empty;
            internal string sideTexture = string.Empty;

            protected override void Set()
            {
                UpdateTextures(bottomTexture, topTexture, sideTexture, sideTexture, sideTexture, sideTexture);
            }

            internal void ChangeTexture(string b, string t, string s)
            {
                string path1 = Path.Combine("Assets", "Images", bottomTexture);
                string path2 = Path.Combine("Assets", "Images", topTexture);
                string path3 = Path.Combine("Assets", "Images", sideTexture);

                bottomTexture = path1;
                topTexture = path2;
                sideTexture = path3;

                Set();
            }
        }
    }
}
