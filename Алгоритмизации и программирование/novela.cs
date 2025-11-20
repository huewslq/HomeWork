using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace novela
{
    internal class Program
    {
        static void Main(string[] args)
        {
            while (true) {
                Console.WriteLine("Введите ваш nickname: ");
                string nickname = Console.ReadLine();

                Console.WriteLine($"Здравствуй, {nickname}! \nВы зашли в шд бравлстарс");
                Console.WriteLine($"Вы появились на карте, куда пойдете? 1: Налево 2: Залутать банку 3: Направо");
                byte action_1 = Convert.ToByte(Console.ReadLine());

                if (action_1 == 1)
                {
                    Console.WriteLine("Вы пошли на право и увидели 2 банки, но к вам уже бежал леон, что будете делать? 1: Соберу банку 2: Убегу");
                    byte lyt_or_run = Convert.ToByte(Console.ReadLine());
                    if (lyt_or_run == 1)
                    {
                        Console.WriteLine("Вы начали лутать банки, леон по вам стрелять\nВы успешно залутали банки, что дальше?  1: Начать файтиться с леоном 2: Убежать");
                        byte fifht_or_run = Convert.ToByte(Console.ReadLine());
                        if (fifht_or_run == 1)
                        {
                            Console.WriteLine("вы успешно убили леона. Что дальше? 1: Пойти в центр,  2: Пойти вправо");
                            byte go_center_or_right = Convert.ToByte(Console.ReadLine());
                            if (go_center_or_right == 1)
                            {
                                Console.WriteLine("Вы пришли в центр и там идет файт Бо против Эмз. 1: Вмешаться 2: Уйти");
                                byte fight_or_run = Convert.ToByte(Console.ReadLine());
                                if (fight_or_run == 1)
                                {
                                    Console.WriteLine("Вы начали стрелять по Бо и успешно его убили,\nно пока вы файтились к вас пришла еще Нита и вместе с эмз они вас убили");
                                    Console.WriteLine("Вы проиграли");
                                }
                                else
                                {
                                    Console.WriteLine("Вы ушли и нашли еще банок, в итоге заняли 2 место!");
                                }
                            }
                            else
                            {
                                Console.WriteLine("Вы успешно дошли вправо и залутали еще банок, вы видите файт между леоном и Нитой. Вы пойдете к ним? 1: нет, 2: да");
                                byte go_leon_and_nita = Convert.ToByte(Console.ReadLine());
                                if (go_leon_and_nita == 1)
                                {
                                    Console.WriteLine("Вы не пошли к ним, но на вас напал рико с 10 банками и убил вас, к сожалению вы проиграли");
                                }
                                else
                                {
                                    Console.WriteLine("Вы начали файт с леоном и Нитой, вы успешно убили леона, но у вас осталось 2000хп" +
                                        "\nВы уже потеряли надежду на победу" +
                                        "\nНо вдруг происходит чудо и вы еще убиваете и Нитой и побеждаете в ШД!!!!!!!!!");
                                }
                            }
                        }
                        else
                        {
                            Console.WriteLine("Вы убежали и спрятались в кустах, леон вас не нашел");
                            Console.WriteLine("Что дальше? 1: Ждать в кустах 2: Пойти искать банки");
                            byte wait_or_search = Convert.ToByte(Console.ReadLine());
                            if (wait_or_search == 1)
                            {
                                Console.WriteLine("Вы дождались конца игры в кустах и заняли 3 место!");
                            }
                            else
                            {
                                Console.WriteLine("Вы пошли искать банки и наткнулись на Шелли с супером... Вы проиграли");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Вы убежали от леона, но встретили Кольта. Что будете делать? 1: Атаковать 2: Продолжать убегать");
                        byte attack_colt = Convert.ToByte(Console.ReadLine());
                        if (attack_colt == 1)
                        {
                            Console.WriteLine("Вы атаковали Кольта и убили его! Получили с него 2 банки.");
                        }
                        else
                        {
                            Console.WriteLine("Кольт догнал вас и убил своим супером. Вы проиграли.");
                        }
                    }
                }
                else if (action_1 == 2)
                {
                    Console.WriteLine("Вы пошли залутать банку и нашли 2 банки!");
                    Console.WriteLine("Но тут на вас напал Ворон, что будете делать? 1: Вступить в файт 2: уйти 3: Спрятаться в кустах");
                    byte voron_action = Convert.ToByte(Console.ReadLine());

                    if (voron_action == 1)
                    {
                        Console.WriteLine("Вы начали файт с Вороном, у вас осталось 1500 хп. Что делать? 1: Убегать 2: Продолжать файт");
                        byte voron_crow2 = Convert.ToByte(Console.ReadLine());
                        if (voron_crow2 == 1)
                        {
                            Console.WriteLine("Вы смогли убежать в скорем убив его и выйграли в шд");
                            Console.WriteLine("Вы собрали много банок и заняли 1 место! Поздравляем!");
                        }
                        else
                        {
                            Console.WriteLine("Вы продолжали файт, но Ворон добил вас... Вы проиграли");
                        }
                    }
                    else if (voron_action == 2)
                    {
                        Console.WriteLine("Вы отступили и встретили поко который тимился с вами. 1: Согласиться 2: Отказаться\"");
                        byte poko_team = Convert.ToByte(Console.ReadLine());
                        if (poko_team == 1)
                        {
                            Console.WriteLine("Вы затимились с поко и вы победили всех, но когда остались 1 на 1, он ушел в газ и умер и вы заняли топ 1 в ШДДДДД!!!!!!!!!");
                        }
                        else
                        {
                            Console.WriteLine("поко обиделся и атаковал вас... Вы не ожидали этого и проиграли");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Вы спрятались в кустах, Ворон вас не нашел");
                        Console.WriteLine("Из кустов вы увидели файт между Шелли и Эль Примо. У них был очень сильный файт,\n" +
                            "Но в конце концов Шелли убила эль примо 1: Напасть на шелли 2: Ждать дальше");

                        byte attack_shelli = Convert.ToByte(Console.ReadLine());
                        if (attack_shelli == 1)
                        {
                            Console.WriteLine("Вы удачно напали на шелли у которой было 1500хп и смогли одалеть ее и вы заняли топ 1 в ШДДДДД!!!!!!");
                        }
                        else
                        {
                            Console.WriteLine("пока вы ждали, зона сузилась и вы умерли...");
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Вы пошли направо и наткнулись на нашли сундук с банками где рядом стоит френк!");
                    Console.WriteLine("Что будете делать? 1: атакуете Фрэнка 2: уйдете 3: Подождать");
                    byte frank_action = Convert.ToByte(Console.ReadLine());

                    if (frank_action == 1)
                    {
                        Console.WriteLine("вы напали Фрэнка, но у него много банок");
                        Console.WriteLine("френк кидает своб ульту! 1: увернуться 2: Продолжать атаковать");
                        byte frank_super = Convert.ToByte(Console.ReadLine());
                        if (frank_super == 1)
                        {
                            Console.WriteLine("Вы успешно увернулись от ульты Фрэнка и убили его!");
                            Console.WriteLine("Вы получили 10 банок из сундука! И с помощью них смогли всем убить и выйграли!!!");
                        }
                        else
                        {
                            Console.WriteLine("френк попал вас своей ультой и убил... Вы проиграли");
                        }
                    }
                    else if (frank_action == 2)
                    {
                        Console.WriteLine("Вы обошли Фрэнка и нашли много банок после файта");
                        Console.WriteLine("Теперь вы самый сильный на карте! что будете делать? 1: Войти в кураж и убивать всех 2: Аккуратно отыграть");
                        byte kyrazh = Convert.ToByte(Console.ReadLine());
                        if (kyrazh == 1)
                        {
                        Console.WriteLine("Вы вошли в кураж, убили первого, второго, но у вас после файтов осталось совсем мало хп и в концце вас добили и вы заняли второе место");
                        }
                        else
                        {
                            Console.WriteLine("Вы аккуратно убили первого, второго и остались 1 на 1, после жесткого файта вы успешно его выйграли с стали топ 1");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Вы решили подождать...");
                        Console.WriteLine("К Фрэнку подошел другой боец и начал с ним файт. 1: Вмешаться 2: Продолжать ждать");
                        byte wait_more = Convert.ToByte(Console.ReadLine());
                        if (wait_more == 1)
                        {
                            Console.WriteLine("Вы атаковали ослабленного Фрэнка и забрали все банки! и выйграли!!!");
                        }
                        else
                        {
                            Console.WriteLine("Пока вы ждали френк его убил и у него стало еще больше банок, он вас заметил и убил");
                        }
                    }
                }

                Console.WriteLine("Спасибо за игру! Нажмите любую клавишу для выхода, чтобы сыграть снова нажмите 1");
                string repeat = Console.ReadLine();
                if (repeat == "1") {
                    continue;
                }
                else {
                    Console.WriteLine("Досвидание!");   
                    break;
                    }
            }
        }
    }
}