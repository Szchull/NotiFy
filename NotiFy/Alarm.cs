using System;
using System.Collections.Generic;
using System.Linq;
using System.Media;
using System.Text;
using System.Threading.Tasks;

namespace Opera
{
    public class Alarm
    {
        private SoundPlayer player = new SoundPlayer("Resources\\Alarm.wav");

        public Alarm() 
        {
            
        }
        private bool isPlaying = false;
        public void AlarmCal()
        {
            if (player != null)
            {
                // Eğer ses çalmıyorsa başlat, çalıyorsa durdur
                if (!isPlaying)
                {
                    player.Play();
                    isPlaying = true;
                  
                }
                else
                {
                    player.Stop();
                    isPlaying = false;
                    
                }
            }
        }
        public void PlayAlarm()
        {
            if (player != null)
            {
                if (player != null)
                {
                player.Play();
                isPlaying = true;
                }
            }
        }
        public void Sustur()
        { 
            if (player != null)
            {
               player.Stop();
               isPlaying = false;
            } 
        }
        

    }
}
