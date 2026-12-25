using UnityEngine;
using System;
using System.Collections.Generic;

namespace WorldObjectTypes.HoverCraft.Shared
{
    public static class ThrustersColorSerializer
    {
        public static Dictionary<object, object> Serialize(ThrustersColor thrustersColor)
        {
            int colorsLength = thrustersColor.colors.Length;
            int alphasLength = thrustersColor.alphas.Length;
            Dictionary<object, object> dictionary = new Dictionary<object, object>();
            dictionary.Add(ThrustersColorKey(""), true);
            dictionary.Add(ThrustersColorKey("_colors"), colorsLength);
            dictionary.Add(ThrustersColorKey("_alphas"), alphasLength);
            for (int i = 0; i < colorsLength; i++)
            {
                dictionary.Add(ThrustersColorKey("_color-" + i + "-R"), thrustersColor.colors[i].color.r);
                dictionary.Add(ThrustersColorKey("_color-" + i + "-G"), thrustersColor.colors[i].color.g);
                dictionary.Add(ThrustersColorKey("_color-" + i + "-B"), thrustersColor.colors[i].color.b);
                dictionary.Add(ThrustersColorKey("_color-" + i + "-time"), thrustersColor.colors[i].time);
            }
            for (int j = 0; j < alphasLength; j++)
            {
                dictionary.Add(ThrustersColorKey("_alpha-" + j + "-a"), thrustersColor.alphas[j].alpha);
                dictionary.Add(ThrustersColorKey("_alpha-" + j + "-time"), thrustersColor.alphas[j].time);
            }
            return dictionary;
        }

        private static string ThrustersColorKey(string addOn)
        {
            return "thrustersColor" + addOn;
        }

        public static ThrustersColor Deserialize(Dictionary<object, object> dict)
        {
            try
            {
                if (!(bool)dict[ThrustersColorKey("")])
                {
                    return HoverCraftVisualization.DefaultThrustersColor;
                }
                int colorsLength = (int)dict[ThrustersColorKey("_colors")];
                int alphasLength = (int)dict[ThrustersColorKey("_alphas")];
                ThrustersColor result = default;
                ThrustersColorColorKey[] colors = new ThrustersColorColorKey[colorsLength];
                for (int i = 0; i < colorsLength; i++)
                {
                    float r = (float)dict[ThrustersColorKey("_color-" + i + "-R")];
                    float g = (float)dict[ThrustersColorKey("_color-" + i + "-G")];
                    float b = (float)dict[ThrustersColorKey("_color-" + i + "-B")];
                    float time = (float)dict[ThrustersColorKey("_color-" + i + "-time")];
                    colors[i] = new ThrustersColorColorKey
                    {
                        color = new ColorRGB { r = r, g = g, b = b },
                        time = time
                    };
                }
                result.colors = colors;
                ThrustersColorAlphaKey[] alphas = new ThrustersColorAlphaKey[alphasLength];
                for (int j = 0; j < alphasLength; j++)
                {
                    float alpha = (float)dict[ThrustersColorKey("_alpha-" + j + "-a")];
                    float time = (float)dict[ThrustersColorKey("_alpha-" + j + "-time")];
                    alphas[j] = new ThrustersColorAlphaKey { alpha = alpha, time = time };
                }
                result.alphas = alphas;
                return result;
            }
            catch (Exception ex)
            {
                Debug.LogError("Could not interpret thruster color from dictionary: " + ex.Message);
                return HoverCraftVisualization.DefaultThrustersColor;
            }
        }

        public static void FillInData(Dictionary<object, object> dict, Dictionary<object, object> toAdd)
        {
            foreach (KeyValuePair<object, object> item in toAdd)
            {
                dict.Add(item.Key, item.Value);
            }
        }
    }
}
