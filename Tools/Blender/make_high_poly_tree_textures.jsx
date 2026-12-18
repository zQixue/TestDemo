// Generate URP-friendly tree textures with Photoshop.
(function () {
    app.displayDialogs = DialogModes.NO;
    try { app.visible = false; } catch (e) {}
    var logFile = new File("F:/Project/OtherProject/TestDemo/Tools/Blender/Output/photoshop_log.txt");
    var logFolder = logFile.parent;
    if (!logFolder.exists) logFolder.create();

    function writeLog(message) {
        logFile.open("w");
        logFile.write(message);
        logFile.close();
    }

    function closeAll() {
        while (app.documents.length > 0) {
            app.documents[0].close(SaveOptions.DONOTSAVECHANGES);
        }
    }

    function makeDocument(name, width, height, transparent) {
        var fill = transparent ? DocumentFill.TRANSPARENT : DocumentFill.WHITE;
        return app.documents.add(width, height, 72, name, NewDocumentMode.RGB, fill);
    }

    function savePng(doc, path) {
        doc.flatten();
        var options = new PNGSaveOptions();
        options.interlaced = false;
        doc.saveAs(new File(path), options, true, Extension.LOWERCASE);
        doc.close(SaveOptions.DONOTSAVECHANGES);
    }

    function randomBetween(minimum, maximum) {
        return minimum + Math.random() * (maximum - minimum);
    }

    function makeBarkTexture() {
        var doc = makeDocument("TreeBarkHigh_2K", 2048, 2048, false);
        var layer = doc.artLayers.add();
        doc.activeLayer = layer;

        var base = new SolidColor();
        base.rgb.red = 85;
        base.rgb.green = 50;
        base.rgb.blue = 30;
        doc.selection.selectAll();
        doc.selection.fill(base);
        layer.applyAddNoise(35, NoiseDistribution.GAUSSIAN, true);
        layer.applyMotionBlur(80, 180);
        layer.applyGaussianBlur(1.2);

        // Long dark fissures.
        for (var i = 0; i < 16; i++) {
            var streak = doc.artLayers.add();
            doc.activeLayer = streak;
            var dark = new SolidColor();
            dark.rgb.red = randomBetween(16, 34);
            dark.rgb.green = randomBetween(10, 22);
            dark.rgb.blue = randomBetween(6, 14);
            doc.selection.selectAll();
            doc.selection.fill(dark);
            streak.opacity = randomBetween(14, 32);
            streak.applyAddNoise(randomBetween(24, 45), NoiseDistribution.GAUSSIAN, true);
            streak.applyMotionBlur(randomBetween(72, 96), randomBetween(120, 300));
            streak.blendMode = BlendMode.MULTIPLY;
        }

        // Warm ridges.
        for (var j = 0; j < 12; j++) {
            var ridge = doc.artLayers.add();
            doc.activeLayer = ridge;
            var warm = new SolidColor();
            warm.rgb.red = randomBetween(125, 170);
            warm.rgb.green = randomBetween(72, 100);
            warm.rgb.blue = randomBetween(42, 62);
            doc.selection.selectAll();
            doc.selection.fill(warm);
            ridge.opacity = randomBetween(10, 22);
            ridge.applyAddNoise(randomBetween(18, 34), NoiseDistribution.GAUSSIAN, true);
            ridge.applyMotionBlur(randomBetween(74, 92), randomBetween(80, 220));
            ridge.blendMode = BlendMode.OVERLAY;
        }

        doc.flatten();
        doc.activeLayer.applyAddNoise(4, NoiseDistribution.GAUSSIAN, true);
        savePng(doc, "F:/Project/OtherProject/TestDemo/Assets/Textures/BlenderTree/TreeBark_High_2K.png");
    }

    function addSubPath(anchorPoints, closed) {
        var subPath = new SubPathInfo();
        subPath.kind = ShapeKind.PATH;
        subPath.closed = closed;
        subPath.operation = ShapeOperation.SHAPEADD;
        subPath.subPathItems = [];
        for (var i = 0; i < anchorPoints.length; i++) {
            var p = anchorPoints[i];
            var item = new SubPathItem();
            item.kind = PointKind.SMOOTHPOINT;
            item.anchor = [p[0], p[1]];
            item.leftDirection = [p[2], p[3]];
            item.rightDirection = [p[4], p[5]];
            subPath.subPathItems.push(item);
        }
        return subPath;
    }

    function makeLeafTexture() {
        var doc = makeDocument("TreeLeafHigh_2K", 2048, 2048, true);
        var layer = doc.artLayers.add();
        doc.activeLayer = layer;

        // Smooth, pointed low-poly-to-high-poly compatible leaf silhouette.
        var leafPath = doc.pathItems.add("LeafSilhouette", [
            addSubPath([
                [1024, 90, 1240, 220, 1440, 440],
                [1440, 660, 1330, 850, 1180, 990],
                [1024, 1960, 810, 1680, 610, 1420],
                [500, 1180, 400, 900, 440, 680],
                [560, 440, 780, 220, 1024, 90]
            ], true).subPathItems
        ]);

        doc.selection.select(leafPath.subPathItems);
        var base = new SolidColor();
        base.rgb.red = 47;
        base.rgb.green = 108;
        base.rgb.blue = 42;
        doc.selection.fill(base);
        layer.applyAddNoise(22, NoiseDistribution.GAUSSIAN, true);
        layer.applyGaussianBlur(2.0);

        // Broad light patch across the upper half.
        var light = doc.artLayers.add();
        doc.activeLayer = light;
        var lightColor = new SolidColor();
        lightColor.rgb.red = 84;
        lightColor.rgb.green = 160;
        lightColor.rgb.blue = 66;
        doc.selection.selectAll();
        doc.selection.fill(lightColor);
        light.applyGaussianBlur(220);
        light.opacity = 38;

        // Main vein.
        var veinLayer = doc.artLayers.add();
        doc.activeLayer = veinLayer;
        var dark = new SolidColor();
        dark.rgb.red = 31;
        dark.rgb.green = 70;
        dark.rgb.blue = 31;
        doc.selection.selectAll();
        doc.selection.fill(dark);
        veinLayer.applyGaussianBlur(120);
        veinLayer.opacity = 55;

        var centerVein = doc.pathItems.add("CenterVein", [
            addSubPath([
                [1024, 110, 1028, 700, 1022, 1900],
                [1022, 1900, 1018, 700, 1024, 110]
            ], true).subPathItems
        ]);
        try {
            centerVein.strokePath(ToolType.PENCIL);
        } catch (pathError) {}

        var sideVeins = [];
        for (var v = 0; v < 8; v++) {
            var y = 320 + v * 190;
            var width = 150 - v * 6;
            sideVeins.push(addSubPath([
                [1024, y, 1024 + width, y + 110, 1024 + width * 1.45, y + 200],
                [1024 + width * 1.45, y + 200, 1024 + width, y + 110, 1024, y]
            ], true).subPathItems);
            sideVeins.push(addSubPath([
                [1024, y, 1024 - width, y + 110, 1024 - width * 1.45, y + 200],
                [1024 - width * 1.45, y + 200, 1024 - width, y + 110, 1024, y]
            ], true).subPathItems);
        }
        var sidePath = doc.pathItems.add("SideVeins", sideVeins);
        try {
            sidePath.strokePath(ToolType.PENCIL);
        } catch (sidePathError) {}

        doc.selection.deselect();
        savePng(doc, "F:/Project/OtherProject/TestDemo/Assets/Textures/BlenderTree/TreeLeaf_High_2K.png");
    }

    try {
        var outputFolder = new File("F:/Project/OtherProject/TestDemo/Assets/Textures/BlenderTree").parent;
        closeAll();
        makeBarkTexture();
        makeLeafTexture();
        closeAll();
        writeLog("PHOTOSHOP_TEXTURES_OK\nBark=F:/Project/OtherProject/TestDemo/Assets/Textures/BlenderTree/TreeBark_High_2K.png\nLeaf=F:/Project/OtherProject/TestDemo/Assets/Textures/BlenderTree/TreeLeaf_High_2K.png");
    } catch (error) {
        writeLog("PHOTOSHOP_FAILED: " + error.toString() + " line=" + error.line);
        closeAll();
        throw error;
    }
})();