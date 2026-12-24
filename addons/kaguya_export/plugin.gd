@tool
extends EditorPlugin

var exporter := KaguyaExport.new()

func _enter_tree() -> void:
    add_export_plugin(exporter)

func _exit_tree() -> void:
    remove_export_plugin(exporter)

class KaguyaExport extends EditorExportPlugin:
    const SOURCE := "res://kaguya.data/"
    const CONFIG := "kaguya-config.json"
    const LEGACY := "kaguya-skin.json"

    func _get_name() -> String:
        return "KaguyaData"

    func _export_begin(_features: PackedStringArray, _debug: bool, _path: String, _flags: int) -> void:
        var entry := CONFIG if FileAccess.file_exists(SOURCE + CONFIG) else LEGACY
        if not FileAccess.file_exists(SOURCE + entry):
            push_error("Missing Kaguya configuration in " + SOURCE)
            return
        var data = JSON.parse_string(FileAccess.get_file_as_string(SOURCE + entry))
        var id: String = str(data.get("modId", "")) if data is Dictionary else ""
        if id.is_empty() or not id.is_valid_filename() or id in [".", ".."]:
            push_error("Invalid modId in " + SOURCE + entry)
            return
        for file in [CONFIG, LEGACY]:
            var source: String = SOURCE + file
            if FileAccess.file_exists(source):
                add_file("res://" + id + "/kaguya.data/" + file, FileAccess.get_file_as_bytes(source), false)
