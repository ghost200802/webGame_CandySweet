// // ©2015 - 2024 Candy Smith
// // All rights reserved
// // Redistribution of this software is strictly not allowed.
// // Copy of this software can be obtained from unity asset store only.
// // THE SOFTWARE IS PROVIDED "AS IS", WITHOUT WARRANTY OF ANY KIND, EXPRESS OR
// // IMPLIED, INCLUDING BUT NOT LIMITED TO THE WARRANTIES OF MERCHANTABILITY,
// // FITNESS FOR A PARTICULAR PURPOSE AND NON-INFRINGEMENT. IN NO EVENT SHALL THE
// // AUTHORS OR COPYRIGHT HOLDERS BE LIABLE FOR ANY CLAIM, DAMAGES OR OTHER
// // LIABILITY, WHETHER IN AN ACTION OF CONTRACT, TORT OR OTHERWISE, ARISING FROM,
// // OUT OF OR IN CONNECTION WITH THE SOFTWARE OR THE USE OR OTHER DEALINGS IN
// // THE SOFTWARE.

using System.Collections;
using UnityEngine;
using System;
using UomaWeb;
using UomaWeb.Models;

namespace SweetSugar.Scripts.MapScripts
{
    public class PlayerPrefsMapProgressManager : IMapProgressManager
    {
        private int currentLevel;
        private int tempsaveCounter;

        public int CurrentLevel
        {
            get
            {
                if (currentLevel == 0) currentLevel = GetLastLevel();
                return currentLevel;
            }
            set => currentLevel = value;
        }

        public PlayerPrefsMapProgressManager()
        {
        }

        public string GetLevelKey(int number)
        {
            return string.Format("Level.{0:000}.StarsCount", number);
        }

        public string GetScoreKey(int number)
        {
            return string.Format("Level.{0:000}.Score", number);
        }

        public int LoadLevelStarsCount(int level)
        {
            if (level == 0 || !UomaDataManager.HasGameData()) return 1;

            var gameLevelData = GameHelper.GetLevelData(level);

            return gameLevelData.IsComplete == 1 ? 3 : 0;
        }

        public IEnumerator SaveLevelStarsCount(int level, int starsCount, Action<(int successCode, int currLevel, int currencyNum)> onComplete)
        {
            PlayerPrefs.SetInt(GetLevelKey(level), starsCount);
            if (GetLastLevel() < level) PlayerPrefs.SetInt("LastLevel", level);
            PlayerPrefs.Save();

            yield return UomaController.Instance.CompleteLevel(level, starsCount, 
                (action) => 
                {
                    onComplete.Invoke((action.successCode, action.currLevel, action.currencyNum)); // 从回调参数解构元组字段
                });
        }

        public void ClearLevelProgress(int level)
        {
            PlayerPrefs.DeleteKey(GetLevelKey(level));
        }

        public int GetLastLevel()
        {
            while (LoadLevelStarsCount(tempsaveCounter) > 0)
            {
                tempsaveCounter++;
            }

            return tempsaveCounter;
        }
    }
}
