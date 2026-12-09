extends SceneTree
## Launch with --script res://tools/godot/previa-cais.gd.
## F8 switches between the whole settlement and the regular player camera.
## Pass --cais-arte-classica as a user argument for the procedural comparison.

class CaisOverview extends Camera2D:
    var player: Node2D
    var player_camera: Camera2D
    var surface: Node2D
    var bounds: Rect2
    var overview := true

    func _ready() -> void:
        get_viewport().size_changed.connect(_frame_village)
        _frame_village()
        make_current()

    func _frame_village() -> void:
        var view := get_viewport_rect().size
        var fit := minf(view.x / bounds.size.x, view.y / bounds.size.y)
        zoom = Vector2.ONE * fit
        global_position = bounds.get_center()
        force_update_scroll()

    func _process(_delta: float) -> void:
        if overview and (player.get_parent() != surface or not bounds.has_point(player.global_position)):
            _show_player()

    func _input(event: InputEvent) -> void:
        if event is InputEventKey and event.pressed and not event.echo and event.physical_keycode == KEY_F8:
            if overview:
                _show_player()
            elif player.get_parent() == surface and bounds.has_point(player.global_position):
                overview = true
                _frame_village()
                make_current()
            get_viewport().set_input_as_handled()

    func _show_player() -> void:
        overview = false
        player_camera.make_current()
        player_camera.reset_smoothing()
        player_camera.force_update_scroll()

func _initialize() -> void:
    call_deferred("_open")

func _open() -> void:
    OS.set_environment("MURIN_EDITOR_CAIS", "1")
    var classic := OS.get_cmdline_user_args().has("--cais-arte-classica")
    OS.set_environment("MURIN_CAIS_ARTE_RASTER", "0" if classic else "1")
    var game := (load("res://src/Plains/Plains.tscn") as PackedScene).instantiate()
    game.set("ShowIntro", false)
    game.set("Seed", 20261126)
    game.set("SavePath", "user://teste_codex_cais_visao_geral.json")
    root.add_child(game)
    current_scene = game
    await process_frame

    var world := game.get_node("World")
    var surface := world.get_node("Objects") as Node2D
    var player := surface.get_node("Player") as Node2D
    var ground := world.get_node("CaisDaLanterna_Chao/Chao") as Node2D
    var village := surface.get_node("CaisDaLanterna") as Node2D
    var dock: Rect2 = ground.get("Dock")
    var fence_bottom := 0.0
    for piece in village.get_children():
        if piece.get("Kind") == 0: # VillagePiece.PieceKind.FenceH
            fence_bottom = maxf(fence_bottom, piece.position.y)
    var near_side := village.to_global(Vector2(-44, -83))
    var far_side := village.to_global(Vector2(dock.end.x + 82, fence_bottom + 43))
    var bounds := Rect2(near_side, far_side - near_side).abs()
    player.global_position = village.to_global(Vector2(392, dock.get_center().y + 35))
    player.get_node("Camera").reset_smoothing()
    game.get_node("DiaNoite").set("Hour", 13.0)

    var overview := CaisOverview.new()
    overview.bounds = bounds
    overview.player = player
    overview.player_camera = player.get_node("Camera") as Camera2D
    overview.surface = surface
    world.add_child(overview, true)
    overview.name = "CameraVisaoDoCais"
    await process_frame
    game.get("Hud").call("Toast", "F8 · alternar entre a vista do Cais e a câmera do personagem", false)

    var destination := OS.get_environment("MURIN_CAIS_CAPTURE")
    if destination.is_empty():
        var editor := preload("res://tools/godot/editor-cais.gd").new()
        editor.game = game
        editor.overview = overview
        world.add_child(editor)
    if not destination.is_empty():
        await create_timer(0.9).timeout
        await RenderingServer.frame_post_draw
        var result := root.get_texture().get_image().save_png(destination)
        print("Cais: zoom %.3f, panorama %s, captura %s" % [overview.zoom.x, bounds.size, error_string(result)])
        quit(result)
