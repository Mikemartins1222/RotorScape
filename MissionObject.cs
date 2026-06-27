using System.Collections;
using System.Collections.Generic;
using UnityEngine;


[CreateAssetMenu(fileName = "missionattributes", menuName = "Mission/NewMission")]
    public class MissionObject : ScriptableObject
    {
        [Header("Quantidade de Reféns para salvar")]
        public int scriptableTotalRescueHostage;

        [Header("Total de Hostages no cenário")]
        public int scriptableHostagesInStage;

        
        [Header("Quantidade mínima de Hostages vivos no cenário para serem salvos")]
        public int scriptableMinHostageSaves;

         [Header("Quantidade de alvos no cenário, se houverem")]
        public int scriptableTargetsInStage;

        public bool secondaryObjective; 

        [Header("Indexador de desbloqueio da próxima fase")]
        public int scriptableUnlockNextStageIndex;

        [Header("Briefing da Missão")]
        public string scriptableBriefingMission;

         [Header("Briefing da Missão")]
        public string scriptableNameMission;



    }

