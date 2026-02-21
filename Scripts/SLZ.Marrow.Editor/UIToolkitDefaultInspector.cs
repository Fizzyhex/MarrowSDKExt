// i think someone at slz may have wrote script purely because they hate us
// Responsible for 'Header' attributes not rendering, and broken list dragging behaviour.
// See: https://discussions.unity.com/t/filldefaultinspector-ignores-header-attributes/886403
// 
//  
// using UnityEditor;
// using UnityEngine;
// using UnityEngine.UIElements;
//
// [CanEditMultipleObjects]
// [CustomEditor(typeof(UnityEngine.Object), editorForChildClasses: true)]
// public class UIToolkitDefaultInspector : Editor
// {
//     public override VisualElement CreateInspectorGUI()
//     {
//         var root = new VisualElement();
//         UnityEditor.UIElements.InspectorElement.FillDefaultInspector(root, serializedObject, this);
//         return root;
//     }
// }