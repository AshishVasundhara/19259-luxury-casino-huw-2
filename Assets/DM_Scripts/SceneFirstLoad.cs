/*
 * Created on 2023
 *
 * Copyright (c) 2023 dotmobstudio
 * Support : dotmobstudio@gmail.com
 */
using UnityEngine;

public class SceneFirstLoad : SceneClass
{
	private void Start()
	{
		Application.targetFrameRate = GlobalSetting.FPS;
		MonoSingleton<SceneControlManager>.Instance.CurrentScene = this;
		MonoSingleton<SceneControlManager>.Instance.CurrentSceneType = SceneType.FirstLoad;
		MonoSingleton<UIManager>.Instance.HideCoinCurrentMenuLayer();
		MonoSingleton<GameDataLoadManager>.Instance.MoveToLobbyScene();
	}
}
