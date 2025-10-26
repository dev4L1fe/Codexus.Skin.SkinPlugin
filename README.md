# Codexus.Skin.SkinPlugin
A Plugin For Codexus to Support Netease Skin Load

###注意:此插件需在客户端调用相应的接口来加载皮肤仅靠插件不能支持皮肤加载

## 快速开始
### C2S
需要在客户端调用 **SPacketPluginMessage** 向插件传递对应数据
**Channel: netease:skin_channel **
```javascript
{
	"target_id": "PlayerUUID" //Player_UUID
}
```
### S2C
需要在客户端拦截 **CPacketPluginMessage** 获取对应的插件数据
**Channel: netease:skin_channel **
```javascript
{
	"player_id": "PlayerUUID", //Player_UUID
	"skin_id": "", //String
	"skin_url": "",//String
	"skin_mode": 1 // 0:Steve , 1:Alex
}
```

**部分皮肤如:
Domcer(CustomSkinLoader) ，
Heypixel(S2CEvent BedRock Skin) ，
以及其他服务器自身处理的Skin
目前均无法处理(如果您有 思路/实现方式) 可以提交PR**
