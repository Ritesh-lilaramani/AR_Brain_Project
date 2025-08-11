import UIKit
import SceneKit
import ARKit
import Muse

class ViewController: UIViewController, ARSCNViewDelegate, IXNMuseListener, IXNMuseDataListener {

    @IBOutlet var sceneView: ARSCNView!

    var museManager: IXLNMuseManagerIos!
    var muse: IXNMuse?
    var eegNode: SCNNode!

    override func viewDidLoad() {
        super.viewDidLoad()

        // AR setup
        let scene = SCNScene()
        sceneView.scene = scene
        sceneView.delegate = self
        sceneView.autoenablesDefaultLighting = true

        // EEG Visualization Node
        eegNode = createEEGNode()
        sceneView.scene.rootNode.addChildNode(eegNode)

        // Muse setup
        museManager = IXLNMuseManagerIos.sharedManager()
        museManager.add(self)
        museManager.startListening()
    }

    func createEEGNode() -> SCNNode {
        let plane = SCNPlane(width: 0.1, height: 0.05)
        plane.firstMaterial?.diffuse.contents = UIColor.blue
        let node = SCNNode(geometry: plane)
        node.position = SCNVector3(0, 0, -0.5) // In front of camera
        return node
    }

    // MARK: Muse Connection
    func receiveMuseList(_ museList: [Any]!) {
        if let availableMuse = museList.first as? IXNMuse {
            muse = availableMuse
            muse?.register(self, type: IXNMuseDataPacketType.eeg)
            muse?.runAsynchronously()
        }
    }

    // MARK: EEG Data Handling
    func receive(_ packet: IXNMuseDataPacket!, muse: IXNMuse!) {
        if packet.packetType == IXNMuseDataPacketType.eeg {
            let eegValues = packet.values as! [NSNumber]
            let avgEEG = eegValues.map { $0.doubleValue }.reduce(0, +) / Double(eegValues.count)
            DispatchQueue.main.async {
                self.updateEEGVisual(value: avgEEG)
            }
        }
    }

    func updateEEGVisual(value: Double) {
        let intensity = CGFloat(min(max(value / 1000.0, 0.0), 1.0))
        eegNode.geometry?.firstMaterial?.diffuse.contents = UIColor(red: intensity, green: 0, blue: 1 - intensity, alpha: 1)
    }
}
