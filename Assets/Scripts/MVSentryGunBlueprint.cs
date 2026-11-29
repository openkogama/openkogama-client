using System;
using System.Collections.Generic;

public class MVSentryGunBlueprint : MVBlueprintBase
{
    private MVCubeModelInstance editableCubes;
    private MVSentryGun gun;

    public override MVWorldObjectDocumentationType DocumentationType { get => default; }
    public MVCubeModelBase EditableCubesWO { get => default; }

    public MVSentryGunBlueprint(Dictionary<object, object> data, Dictionary<int, MVWorldObjectClient> worldObjects) : base(default(Dictionary<object, object>), default(Dictionary<int, MVWorldObjectClient>)) { }

    public override void Initialize() { }
    public override void InitializeInventory() { }
    public void InitializeCommon() { }
    public override bool CompareWithKoGaMaPackage(MVWorldObjectClient wo, KoGaMaPackageClient koGaMaPackageClient, ref int insertedByProfileId) { return default; }
    public override bool OnEnterObject(EditorStateMachine e) { return default; }
    public override bool OnExitObject(EditorStateMachine e) { return default; }
}
