using System;
using System.Collections.Generic;
using System.Windows;

namespace WpfRpg
{
    public partial class MainWindow : Window, IGameEventListener
    {
        private Player _player;
        private Enemy _enemy;
        private Factory _factory;
        private Decorator _decorator;

        public MainWindow()
        {
            InitializeComponent();
            InitGame();
        }

        private void InitGame()
        {
            
            _factory = new Factory();
            _decorator = new Decorator();

            _player = new Player("Bohater", 35, 35, 10, 1, 0, 20, new MeleeAttack());
            _player.AddListener(this);
            _decorator.AddListener(this);

            _player.AddItem(new HPotion("Mała mikstura"));
            _player.AddItem(new HPotion("Duża mikstura"));
            _player.AddItem(new HPotion("Mała mikstura"));
            _player.AddItem(new HPotion("Duża mikstura"));
            _player.AddItem(new HPotion("Mała mikstura"));
            _player.AddItem(new HPotion("Duża mikstura"));
            _decorator.PutOn(new ArmorPiece("Sword", 11, 3));
            _decorator.PutOn(new ArmorPiece("Chestplate", 0, 15));

            playerName.Content = _player.Name;
            _player.Equipment = _decorator;
            
            SpawnEnemy();
            UpdatePlayerUI();
            UpdateExpUI();
            RefreshItemsDropdown();
            updateStatsPanel();        
            }


        private void SpawnEnemy()
        {
            _enemy = _factory.Spawn();
            _enemy.AddListener(this);
            
            enemyName.Content = _enemy.Name;
            enemyLevel.Content = $"Lvl {_enemy.Level}";
            enemyHealthBar.Maximum = _enemy.MaxHealth;
            enemyHealthBar.Value = _enemy.Health;

            OnBattleStart(_enemy);
        }

        private void UpdatePlayerUI()
        {
            playerLevel.Content = $"Lvl {_player.Level}";
            HealthBar.Maximum = _player.MaxHealth;
            HealthBar.Value = _player.Health;
        }

        private void UpdateEnemyUI()
        {
            if (_enemy == null) return;
            enemyHealthBar.Maximum = _enemy.MaxHealth;
            enemyHealthBar.Value = _enemy.Health;
        }

        private void UpdateExpUI()
        {
            levelBar.Maximum = _player.ExperienceToNextLevel;
            levelBar.Value = _player.Experience;
        }

        private void RefreshItemsDropdown()
        {
            itemDropdown.Items.Clear();

            foreach (var item in _player.Items)
                itemDropdown.Items.Add(item.Name);

            if (itemDropdown.Items.Count > 0)
                itemDropdown.SelectedIndex = 0;
        }

        private void Log(string msg)
        {
            logList.Items.Add(msg);
            logList.ScrollIntoView(logList.Items[logList.Items.Count - 1]);
        }

        

        private void useItemBtn_Click(object sender, RoutedEventArgs e)
        {
            if (itemDropdown.SelectedIndex >= 0)
            {
                _player.UseItem(itemDropdown.SelectedIndex);
                RefreshItemsDropdown();
                UpdatePlayerUI();
            }
        }


        public void OnAttack(Character attacker, Character target, int damage)
        {
            Log($"{attacker.Name} atakuje {target.Name} za {damage}. HP celu: {target.Health}");
        }

        public void OnLevelUp(Player player)
        {
            Log($"LEVEL UP! {player.Name} osiągnął poziom {player.Level}!");
            UpdatePlayerUI();
            UpdateExpUI();
        }

        public void OnBattleStart(Enemy enemy)
        {
            Log($"Walka z {enemy.Name}!");
        }

        public void OnEnemyDefeated(Enemy enemy)
        {
            Log($"Pokonałeś {enemy.Name}!");
        }

        public void OnPlayerDefeated(Player player)
        {
            Log($"{player.Name} poległ. Git Gut.");
            Task.Delay(100);
           


            this.Close();
        }

        public void OnItemUsed(Character user, IItem item)
        {
            Log($"{user.Name} używa {item.Name}");
            UpdatePlayerUI();
        }

        public void OnEquipmentPutOn(IStatModifier item)
        {
            Log("Założono: " + item.Name);
        }

        public void OnShowStats(Player player)
        {
            Log($"HP: {player.Health}/{player.MaxHealth} | Atak: {player.AttackPower} | Level: {player.Level}");
        }

        public void OnShowInventory(List<IItem> items)
        {
            Log("Przedmioty: " + (items.Count == 0 ? "brak" : string.Join(", ", items.ConvertAll(i => i.Name))));
        }

        public void OnShowEquipment(IStatModifier[] items)
        {
            var names = new List<string>();

            foreach (var m in items)
                if (m != null) names.Add(m.Name);

            Log("Założone: " + (names.Count == 0 ? "brak" : string.Join(", ", names)));
        }

        private void updateStatsPanel()
        {
            hpStatLabel.Content = $"Hp: {_player.Health}/{_player.MaxHealth}";
            attackStatLabel.Content = $"Power: {_player.AttackPower}";
            levelStatLabel.Content = $"Level: {_player.Level}| XP: {_player.Experience}/{_player.ExperienceToNextLevel}";
            var names = new List<string>(4);

            modifiersList.Items.Clear();
            foreach (var m in _decorator.modifiers)
                if (m != null) {
                    
                    modifiersList.Items.Add(m.Name);
                        };
        }
        

        

        private void attackBtn_Click_1(object sender, RoutedEventArgs e)
        {
            if (_enemy == null || !_enemy.IsAlive())
                SpawnEnemy();

            if (radioBtnMele.IsChecked == true)
                _player.ChooseAttack(new MeleeAttack());
            else
                _player.ChooseAttack(new MagicAttack());

            _player.PerformAttack(_enemy);
            UpdateEnemyUI();

            if (!_enemy.IsAlive())
            {
                OnEnemyDefeated(_enemy);
                _player.GetExp(_enemy.ExperienceReward);
                

                UpdatePlayerUI();
                UpdateExpUI();

                _enemy = null;
                return;
            }

            _enemy.PerformAttack(_player);
            UpdatePlayerUI();

            if (!_player.IsAlive())
            {
                OnPlayerDefeated(_player);
                attackBtn.IsEnabled = false;
            }
        }

        private void statsBtn_Click(object sender, RoutedEventArgs e)
        {
            if (statGrid.Visibility == Visibility.Visible)
            {

                statGrid.Visibility = Visibility.Collapsed;
            }
            else
            {
                updateStatsPanel();
                
                statGrid.Visibility = Visibility.Visible;
            }
        }
    }
}
