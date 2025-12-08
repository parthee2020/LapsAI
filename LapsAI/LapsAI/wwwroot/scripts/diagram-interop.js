function openPalette() {
    var paletteSpace = document.getElementById('palette-space');
    var diagramSpace = document.getElementById('diagram-space');
    if (paletteSpace.style.display === "none") {
        paletteSpace.style.display = "block";
        diagramSpace.style.width = "calc(100% - 250px)";
    } else {
        paletteSpace.style.display = "none";
        diagramSpace.style.width = "100%";
    }
}
