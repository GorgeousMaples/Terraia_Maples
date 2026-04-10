using System;
using System.Collections;
using System.Collections.Generic;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

public class StartPanel : AbstactPanel
{
    public override PanelType type => PanelType.Start;
    
    // 开始按钮
    [SerializeField] private Button startButton;
    // 退出按钮
    [SerializeField] private Button closeButton;
    // 输入框
    [SerializeField] private InputField seedInput;
    // 提示文本
    [SerializeField] private TextMeshProUGUI startText;
    // 输入框提示文本
    private Text placeholder;
    // 当前种子
    private int seed = 50;

    protected override void OnAwake()
    {
        placeholder = seedInput.placeholder as Text;
        startButton.onClick.AddListener(() => StartGame(seed));
        closeButton.onClick.AddListener(Application.Quit);
        seedInput.onEndEdit.AddListener(OnSeedSubmitted);
    }

    private void Start()
    {
        
    }

    public override void OnChange()
    {
        // 暂停游戏时间
        Time.timeScale = 0f;
    }

    private void StartGame(int seed)
    {
        if (!GameManager.instance.isInit)
        {
            // 1. 立即更新UI
            placeholder.text = "种子: " + seed;
            seedInput.enabled = false;
            startText.text = "生成世界中...";
            startButton.enabled = false;
        
            // 2. 强制刷新
            Canvas.ForceUpdateCanvases();
        
            // 3. 延迟一帧，确保UI真的刷新了
            StartCoroutine(DelayedInitWorld(seed));
        }
        else
        {
            UIManager.instance.ChangePanel(PanelType.Game);
        }
    }

    private IEnumerator DelayedInitWorld(int seed)
    {
        // 4. 等待一帧，让UI有机会渲染
        yield return null;
    
        // 5. 现在执行耗时操作
        GameManager.instance.InitWorld(seed);
    
        // 6. 恢复UI
        startText.text = "开始游戏";
        startButton.enabled = true;
        GameManager.instance.isInit = true;
    
        // 7. 切换面板
        UIManager.instance.ChangePanel(PanelType.Game);
    }

    private void OnSeedSubmitted(string text)
    {
        if (int.TryParse(text, out int seedValue))
        {
            seed = seedValue;
        }
        else
        {
            seedInput.text = "";
        }
    }
}
