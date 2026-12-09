extends CanvasLayer

var game: Node
var overview: Camera2D
var panel: PanelContainer
var controls: HBoxContainer
var message: Label
var pointer: Label
var opened := false
var moving := ""
var adding := ""
var mouse_down := false

func _ready() -> void:
    layer = 30
    panel = PanelContainer.new()
    panel.position = Vector2(8, 78)
    add_child(panel)

    var column := VBoxContainer.new()
    panel.add_child(column)
    var toggle := Button.new()
    toggle.text = "F7 · Editor da vila"
    toggle.focus_mode = Control.FOCUS_NONE
    toggle.pressed.connect(_toggle)
    column.add_child(toggle)

    controls = HBoxContainer.new()
    column.add_child(controls)
    for item in [["Poste", "poste"], ["Banco", "banco"], ["Varal", "varal"], ["Canteiro", "canteiro"]]:
        var button := Button.new()
        button.text = item[0]
        button.focus_mode = Control.FOCUS_NONE
        button.button_down.connect(_select_piece.bind(item[1], item[0]))
        controls.add_child(button)
    var undo := Button.new()
    undo.text = "Desfazer"
    undo.focus_mode = Control.FOCUS_NONE
    undo.pressed.connect(_undo)
    controls.add_child(undo)
    var save := Button.new()
    save.text = "Salvar"
    save.focus_mode = Control.FOCUS_NONE
    save.pressed.connect(_save)
    controls.add_child(save)

    message = Label.new()
    column.add_child(message)
    pointer = Label.new()
    pointer.mouse_filter = Control.MOUSE_FILTER_IGNORE
    add_child(pointer)
    controls.hide()
    message.hide()
    pointer.hide()

func _toggle() -> void:
    if not game.call("CaisEditorToggle", not opened):
        return
    _cancel()
    opened = not opened
    if opened:
        overview.set("overview", true)
        overview.make_current()
    controls.visible = opened
    message.visible = opened
    message.text = "Arraste uma peça da paleta ou do mapa. Esc cancela."
    if not opened:
        panel.reset_size()

func _select_piece(kind: String, title: String) -> void:
    _cancel()
    adding = kind
    mouse_down = true
    pointer.text = "+ " + title
    pointer.show()
    message.text = "Solte no mapa ou clique no ponto desejado."

func _cancel() -> void:
    if not moving.is_empty():
        game.call("CaisEditorCancel", moving)
    moving = ""
    adding = ""
    mouse_down = false
    if pointer != null:
        pointer.hide()

func _undo() -> void:
    _cancel()
    message.text = "Última mudança desfeita." if game.call("CaisEditorUndo") else "Nenhuma mudança para desfazer."

func _save() -> void:
    _cancel()
    message.text = str(game.call("CaisEditorSave"))

func _input(event: InputEvent) -> void:
    if event is InputEventKey and event.pressed and not event.echo:
        if event.physical_keycode == KEY_F7:
            _toggle()
            get_viewport().set_input_as_handled()
            return
        if opened and event.physical_keycode == KEY_ESCAPE:
            _cancel()
            get_viewport().set_input_as_handled()
            return
        if opened and event.physical_keycode == KEY_F8:
            _toggle()
            overview.call("toggle_view")
            get_viewport().set_input_as_handled()
            return
    if not opened:
        return
    if event is InputEventMouseMotion:
        pointer.position = event.position + Vector2(10, 8)
        if not moving.is_empty():
            game.call("CaisEditorPreview", moving)
        return
    if not event is InputEventMouseButton or event.button_index != MOUSE_BUTTON_LEFT or event.pressed or not mouse_down:
        return
    mouse_down = false
    if panel.get_global_rect().has_point(event.position):
        if not moving.is_empty():
            _cancel()
        return
    if not moving.is_empty() or not adding.is_empty():
        var placed: bool = game.call("CaisEditorDrop", moving, adding)
        _cancel()
        message.text = "Peça posicionada. Use Salvar para guardar." if placed else "Escolha um ponto dentro da vila."
        get_viewport().set_input_as_handled()

func _unhandled_input(event: InputEvent) -> void:
    if not opened or not event is InputEventMouseButton or event.button_index != MOUSE_BUTTON_LEFT or not event.pressed:
        return
    if adding.is_empty():
        moving = str(game.call("CaisEditorPick"))
    if not moving.is_empty() or not adding.is_empty():
        mouse_down = true
        get_viewport().set_input_as_handled()
